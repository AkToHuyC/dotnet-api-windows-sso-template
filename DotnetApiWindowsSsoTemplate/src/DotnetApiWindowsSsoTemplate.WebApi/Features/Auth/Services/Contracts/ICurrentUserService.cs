using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;

public interface ICurrentUserService
{
    ErrorOr<AppUser> User { get; }
}