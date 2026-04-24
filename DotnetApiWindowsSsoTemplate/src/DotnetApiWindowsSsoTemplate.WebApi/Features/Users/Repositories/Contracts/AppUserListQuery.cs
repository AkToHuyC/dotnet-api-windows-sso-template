using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;

public sealed record AppUserListQuery(int Page, int PageSize, string? Search, Guid? RoleId);

public sealed record AppUserListResult(IReadOnlyList<AppUser> Items, int TotalCount);
