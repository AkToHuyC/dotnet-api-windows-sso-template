using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services;

public sealed class UserContextAccessor : IUserContextAccessor
{
    public ErrorOr<UserContext> Current { get; set; }
}