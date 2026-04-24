using DotnetApiWindowsSsoTemplate.WebApi.Common.Extensions;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.LookupUsers;

public sealed class LookupUsersEndpoint(IDomainUserRepository domainUserRepository)
    : Endpoint<LookupUsersRequest, ErrorOr<IEnumerable<LookupUsersResponse>>>
{
    public override void Configure()
    {
        Get("users/lookup");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override Task<ErrorOr<IEnumerable<LookupUsersResponse>>> ExecuteAsync(LookupUsersRequest req,
        CancellationToken ct)
    {
        return Task.FromResult(
            domainUserRepository
                .Lookup(req.Query)
                .MapValue(v => Enumerable.Select<DomainUser, LookupUsersResponse>(v, u
                    => new LookupUsersResponse(u.Name, u.Email.ToString())))
        );
    }
}
