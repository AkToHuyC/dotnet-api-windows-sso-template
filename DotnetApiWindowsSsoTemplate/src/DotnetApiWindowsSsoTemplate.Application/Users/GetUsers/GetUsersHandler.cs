using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.GetUsers;

public sealed record GetUsersQuery(int Page, int PageSize, string? Search, Guid? RoleId);

public sealed class GetUsersHandler(IAppUserRepository users)
{
    public Task<ErrorOr<AppUserListResult>> HandleAsync(GetUsersQuery query, CancellationToken ct = default) =>
        users.GetPageAsync(new AppUserListQuery(Math.Max(1, query.Page), Math.Clamp(query.PageSize, 1, 100), query.Search, query.RoleId), ct);
}
