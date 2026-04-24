using System.Security.Principal;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Services.Contracts;

public interface IUserMapService
{
    Task<ErrorOr<Guid>> GetIdBySidAsync(SecurityIdentifier sid, CancellationToken cancellationToken = default);
    Task<ErrorOr<SecurityIdentifier>> GetSidByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
