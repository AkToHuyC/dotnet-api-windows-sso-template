using DotnetApiWindowsSsoTemplate.Domain.Roles;
using DotnetApiWindowsSsoTemplate.Application.Realtime;
using DotnetApiWindowsSsoTemplate.Infrastructure.Persistence.TemplateDb;

namespace DotnetApiWindowsSsoTemplate.WebApi.Tests.Infrastructure;

public sealed class ArchitectureBoundaryTests
{
    [Fact]
    public void Domain_And_Application_DoNotDependOnOuterLayers()
    {
        AssertNoForbiddenReferences(typeof(Role).Assembly);
        AssertNoForbiddenReferences(typeof(SyncEntity).Assembly);
    }

    [Fact]
    public void Infrastructure_DoesNotReferenceWebApi()
    {
        var names = typeof(TemplateDbContext).Assembly.GetReferencedAssemblies().Select(x => x.Name);
        Assert.DoesNotContain("DotnetApiWindowsSsoTemplate.WebApi", names);
    }

    [Fact]
    public void WebApi_Features_ContainNoDirectEfQueries()
    {
        var root = FindSolutionDirectory();
        var folder = Path.Combine(root, "src", "DotnetApiWindowsSsoTemplate.WebApi", "Features");
        var forbidden = new[] { "Microsoft.EntityFrameworkCore", "TemplateDbContext", ".AsNoTracking(", ".SaveChangesAsync(" };
        var violations = Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories)
            .Where(path => forbidden.Any(token => File.ReadAllText(path).Contains(token, StringComparison.Ordinal)))
            .Select(path => Path.GetRelativePath(root, path)).ToArray();
        Assert.Empty(violations);
    }

    [Fact]
    public void WebApi_HasNoDirectPersistenceQueries()
    {
        var root = FindSolutionDirectory();
        var directory = Path.Combine(root, "src", "DotnetApiWindowsSsoTemplate.WebApi");
        var forbidden = new[] { "Microsoft.EntityFrameworkCore", "TemplateDbContext", "NpgsqlConnection", "NpgsqlCommand", ".SaveChangesAsync(" };
        var violations = Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Split(Path.DirectorySeparatorChar).Any(segment => segment is "obj" or "bin"))
            .Where(path => forbidden.Any(token => File.ReadAllText(path).Contains(token, StringComparison.Ordinal)))
            .Select(path => Path.GetRelativePath(root, path)).ToArray();
        Assert.Empty(violations);
    }

    [Fact]
    public void WebApi_Endpoints_UseApplicationHandlers_NotRepositories()
    {
        var root = FindSolutionDirectory();
        var featureDir = Path.Combine(root, "src", "DotnetApiWindowsSsoTemplate.WebApi", "Features");
        var violations = Directory.EnumerateFiles(featureDir, "*Endpoint.cs", SearchOption.AllDirectories)
            .Where(path => File.ReadAllText(path).Contains(".Repositories", StringComparison.Ordinal))
            .Select(path => Path.GetRelativePath(root, path)).ToArray();
        Assert.Empty(violations);
    }

    private static void AssertNoForbiddenReferences(System.Reflection.Assembly assembly)
    {
        var names = assembly.GetReferencedAssemblies().Select(x => x.Name).ToArray();
        Assert.DoesNotContain("DotnetApiWindowsSsoTemplate.Infrastructure", names);
        Assert.DoesNotContain("DotnetApiWindowsSsoTemplate.WebApi", names);
        Assert.DoesNotContain("Microsoft.EntityFrameworkCore", names);
    }

    private static string FindSolutionDirectory()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "dotnet-api-windows-sso-template.sln")))
                return dir.FullName;
        throw new DirectoryNotFoundException("Solution not found");
    }
}
