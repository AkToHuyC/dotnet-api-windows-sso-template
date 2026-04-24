using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Models;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Services.Contracts;

public interface IUserContextAccessor
{
    ErrorOr<UserContext> Current { get; set; }
}