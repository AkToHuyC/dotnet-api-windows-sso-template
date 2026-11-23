using DotnetApiWindowsSsoTemplate.Application.Users.Repositories;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Application.Users.GetUserById;

public sealed record GetUserByIdQuery(Guid Id);

public sealed class GetUserByIdHandler(IAppUserRepository users)
{
    public Task<ErrorOr<AppUser>> HandleAsync(GetUserByIdQuery query, CancellationToken ct = default) =>
        users.GetByIdAsync(query.Id, ct);
}
