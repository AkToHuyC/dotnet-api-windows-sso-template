using DotnetApiWindowsSsoTemplate.Domain.Users;

namespace DotnetApiWindowsSsoTemplate.Application.Users.Repositories;

public sealed record AppUserListQuery(int Page, int PageSize, string? Search, Guid? RoleId);

public sealed record AppUserListResult(IReadOnlyList<AppUser> Items, int TotalCount);
