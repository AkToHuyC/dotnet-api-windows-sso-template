using System.DirectoryServices;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Errors;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Options;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories;

public class DomainUserRepository(
    IOptions<LdapDirectoryOptions> directoryOptions,
    ILogger<DomainUserRepository> logger) : IDomainUserRepository
{
    private const string SidField = "objectSid";
    private const string NameField = "name";
    private const string EmailField = "mail";

    public ErrorOr<DomainUser> GetBySid(SecurityIdentifier sid)
    {
        var sidBytes = new byte[sid.BinaryLength];
        sid.GetBinaryForm(sidBytes, 0);
        var sidHex = ToLdapHex(sidBytes);

        var filter = "(&" +
                     "(objectCategory=person)" +
                     "(objectClass=user)" +
                     $"(objectSid={sidHex})" +
                     ")";

        IReadOnlyList<string> searchPaths = [];
        var stopwatch = Stopwatch.StartNew();

        try
        {
            searchPaths = GetConfiguredSearchPaths();

            var searchResult = FindOneInConfiguredSearchPaths(searchPaths, filter);
            if (searchResult is null)
            {
                LogSuccess(nameof(GetBySid), searchPaths.Count, 0, stopwatch.Elapsed);
                return DomainUserErrors.NotFoundBySid(sid);
            }

            var errorOrDomainUser = GetDomainUserFromSearchResult(searchResult);
            if (errorOrDomainUser.IsError)
                return DomainUserErrors.MappingFailed();

            LogSuccess(nameof(GetBySid), searchPaths.Count, 1, stopwatch.Elapsed);
            return errorOrDomainUser.Value;
        }
        catch (Exception ex)
        {
            LogFailure(nameof(GetBySid), searchPaths.Count, stopwatch.Elapsed, ex);
            return MapDirectoryOperationError(nameof(GetBySid), ex);
        }

        static string ToLdapHex(byte[] data)
        {
            var sb = new StringBuilder(data.Length * 3);
            foreach (var b in data) sb.Append('\\').Append(b.ToString("X2"));
            return sb.ToString();
        }
    }

    public ErrorOr<DomainUser> GetByEmail(Email email)
    {
        var safeEmail = EscapeLdapFilterValue(email.ToString());

        var filter = "(&" +
                     "(objectCategory=person)" +
                     "(objectClass=user)" +
                     $"({EmailField}={safeEmail})" +
                     ")";

        IReadOnlyList<string> searchPaths = [];
        var stopwatch = Stopwatch.StartNew();

        try
        {
            searchPaths = GetConfiguredSearchPaths();

            var searchResult = FindOneInConfiguredSearchPaths(searchPaths, filter);
            if (searchResult is null)
            {
                LogSuccess(nameof(GetByEmail), searchPaths.Count, 0, stopwatch.Elapsed);
                return DomainUserErrors.NotFoundByEmail(email);
            }

            var errorOrDomainUser = GetDomainUserFromSearchResult(searchResult);
            if (errorOrDomainUser.IsError)
                return DomainUserErrors.MappingFailed();

            LogSuccess(nameof(GetByEmail), searchPaths.Count, 1, stopwatch.Elapsed);
            return errorOrDomainUser.Value;
        }
        catch (Exception ex)
        {
            LogFailure(nameof(GetByEmail), searchPaths.Count, stopwatch.Elapsed, ex);
            return MapDirectoryOperationError(nameof(GetByEmail), ex);
        }
    }

    public ErrorOr<IEnumerable<DomainUser>> Lookup(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return DomainUserErrors.EmptyQuery();

        var safeQuery = EscapeLdapFilterValue(query.Trim());

        var filter = "(&" +
                     "(objectCategory=person)" +
                     "(objectClass=user)" +
                     "(|" +
                     $"({NameField}=*{safeQuery}*)" +
                     $"({EmailField}=*{safeQuery}*)" +
                     "))";

        IReadOnlyList<string> searchPaths = [];
        var stopwatch = Stopwatch.StartNew();

        try
        {
            searchPaths = GetConfiguredSearchPaths();

            var results = new List<DomainUser>();
            var mappingFailures = 0;

            foreach (var searchPath in searchPaths)
            {
                var batch = FindAllInOu(searchPath, filter);
                results.AddRange(batch.Users);
                mappingFailures += batch.MappingFailures;
            }

            // Дедуп по SID на случай пересечения search base DN.
            var dedup = results
                .GroupBy(user => user.Sid.Value)
                .Select(group => group.First())
                .ToList();

            LogSuccess(nameof(Lookup), searchPaths.Count, dedup.Count, stopwatch.Elapsed);

            if (mappingFailures > 0)
            {
                logger.LogWarning(
                    "LDAP lookup skipped records with mapping errors. Operation={Operation} MappingFailures={MappingFailures}",
                    nameof(Lookup),
                    mappingFailures);
            }

            return dedup;
        }
        catch (Exception ex)
        {
            LogFailure(nameof(Lookup), searchPaths.Count, stopwatch.Elapsed, ex);
            return MapDirectoryOperationError(nameof(Lookup), ex);
        }
    }

    private DirectoryLookupBatch FindAllInOu(string ldapPath, string filter)
    {
        using var searchRoot = new DirectoryEntry(ldapPath);
        using var searcher = CreateSearcher(
            searchRoot,
            filter,
            sizeLimit: directoryOptions.Value.GetLookupSizeLimit(),
            pageSize: directoryOptions.Value.GetLookupPageSize());

        var users = new List<DomainUser>();
        var mappingFailures = 0;

        using var searchResults = searcher.FindAll();
        if (searchResults is null || searchResults.Count == 0)
            return new DirectoryLookupBatch(users, mappingFailures);

        foreach (SearchResult searchResult in searchResults)
        {
            var mapped = GetDomainUserFromSearchResult(searchResult);
            if (!mapped.IsError)
            {
                users.Add(mapped.Value);
                continue;
            }

            mappingFailures++;
        }

        return new DirectoryLookupBatch(users, mappingFailures);
    }

    private SearchResult? FindOneInConfiguredSearchPaths(IReadOnlyList<string> searchPaths, string filter)
    {
        foreach (var searchPath in searchPaths)
        {
            var searchResult = FindOneInOu(searchPath, filter);
            if (searchResult is not null)
                return searchResult;
        }

        return null;
    }

    private SearchResult? FindOneInOu(string ldapPath, string filter)
    {
        using var searchRoot = new DirectoryEntry(ldapPath);
        using var searcher = CreateSearcher(searchRoot, filter, sizeLimit: 1, pageSize: 0);

        return searcher.FindOne();
    }

    private DirectorySearcher CreateSearcher(DirectoryEntry searchRoot, string filter, int sizeLimit, int pageSize)
    {
        var options = directoryOptions.Value;
        var searcher = new DirectorySearcher(searchRoot)
        {
            Filter = filter,
            SearchScope = SearchScope.Subtree,
            SizeLimit = sizeLimit,
            PageSize = pageSize,
            ClientTimeout = options.GetClientTimeout(),
            ServerTimeLimit = options.GetServerTimeLimit(),
        };

        searcher.PropertiesToLoad.AddRange([SidField, NameField, EmailField]);
        return searcher;
    }

    private IReadOnlyList<string> GetConfiguredSearchPaths()
    {
        var searchPaths = directoryOptions.Value.GetSearchPaths();
        if (searchPaths.Count > 0)
            return searchPaths;

        throw new InvalidOperationException(
            $"Configure at least one LDAP search base in '{LdapDirectoryOptions.SectionName}:SearchBaseDns'.");
    }

    private Error MapDirectoryOperationError(string operation, Exception ex)
    {
        return IsTimeout(ex)
            ? DomainUserErrors.DirectoryOperationTimedOut(operation)
            : DomainUserErrors.DirectoryOperationFailed(operation, ex);
    }

    private void LogSuccess(string operation, int searchBaseCount, int resultCount, TimeSpan duration)
    {
        logger.LogInformation(
            "LDAP operation completed. Operation={Operation} SearchBaseCount={SearchBaseCount} ResultCount={ResultCount} DurationMs={DurationMs}",
            operation,
            searchBaseCount,
            resultCount,
            duration.TotalMilliseconds);
    }

    private void LogFailure(string operation, int searchBaseCount, TimeSpan duration, Exception ex)
    {
        logger.LogWarning(
            ex,
            "LDAP operation failed. Operation={Operation} SearchBaseCount={SearchBaseCount} DurationMs={DurationMs} ErrorType={ErrorType}",
            operation,
            searchBaseCount,
            duration.TotalMilliseconds,
            ex.GetType().Name);
    }

    private static bool IsTimeout(Exception ex)
    {
        if (ex is TimeoutException)
            return true;

        return ex is COMException &&
               ex.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase);
    }

    private static ErrorOr<DomainUser> GetDomainUserFromSearchResult(SearchResult searchResult)
    {
        var errorOrSid = GetSidFrom(searchResult);
        var errorOrName = GetNameFrom(searchResult);
        var errorOrEmail = GetEmailFrom(searchResult);

        if (errorOrSid.IsError || errorOrName.IsError || errorOrEmail.IsError)
        {
            var errors = new List<Error>();
            if (errorOrSid.IsError) errors.AddRange(errorOrSid.Errors);
            if (errorOrName.IsError) errors.AddRange(errorOrName.Errors);
            if (errorOrEmail.IsError) errors.AddRange(errorOrEmail.Errors);
            if (errors.Count == 0) errors.Add(DomainUserErrors.MappingFailed());
            return errors;
        }

        return new DomainUser
        {
            Sid = errorOrSid.Value,
            Name = errorOrName.Value,
            Email = errorOrEmail.Value,
        };
    }

    private static ErrorOr<SecurityIdentifier> GetSidFrom(SearchResult searchResult)
    {
        var errorOrSidBytes = GetProp<byte[]>(searchResult, SidField);
        if (errorOrSidBytes.IsError)
            return errorOrSidBytes.Errors;

        if (errorOrSidBytes.Value.Length == 0)
            return DomainUserErrors.EmptyAttribute(SidField);

        try
        {
            return new SecurityIdentifier(errorOrSidBytes.Value, 0);
        }
        catch (Exception ex)
        {
            return DomainUserErrors.AttributeCastFailed(SidField, typeof(SecurityIdentifier), ex);
        }
    }

    private static ErrorOr<string> GetNameFrom(SearchResult searchResult)
    {
        var errorOrName = GetProp<string>(searchResult, NameField);
        if (errorOrName.IsError)
            return errorOrName.Errors;

        if (string.IsNullOrWhiteSpace(errorOrName.Value))
            return DomainUserErrors.EmptyAttribute(NameField);

        return errorOrName.Value;
    }

    private static ErrorOr<Email> GetEmailFrom(SearchResult searchResult)
    {
        var raw = GetProp<string>(searchResult, EmailField);
        if (raw.IsError)
            return raw.Errors;

        if (!Email.TryFrom(raw.Value, out var email))
            return DomainUserErrors.InvalidEmailFormat(raw.Value);

        return email;
    }

    private static ErrorOr<T> GetProp<T>(SearchResult searchResult, string prop)
    {
        if (!searchResult.Properties.Contains(prop))
            return DomainUserErrors.MissingAttribute(prop);

        if (searchResult.Properties[prop].Count == 0)
            return DomainUserErrors.EmptyAttribute(prop);

        try
        {
            return (T)searchResult.Properties[prop][0];
        }
        catch (Exception ex)
        {
            return DomainUserErrors.AttributeCastFailed(prop, typeof(T), ex);
        }
    }

    // Escapes LDAP filter values according to RFC 4515.
    private static string EscapeLdapFilterValue(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return value
            .Replace(@"\", @"\5c")
            .Replace("*", @"\2a")
            .Replace("(", @"\28")
            .Replace(")", @"\29")
            .Replace("\0", @"\00");
    }

    private readonly record struct DirectoryLookupBatch(IReadOnlyList<DomainUser> Users, int MappingFailures);
}
