using DotnetApiWindowsSsoTemplate.WebApi.Common.Extensions;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Endpoints.RegisterUser;

public class RegisterUserEndpoint(IAppUserRepository appUserRepository)
    : Endpoint<RegisterUserRequest, ErrorOr<RegisterUserResponse>>
{
    public override void Configure()
    {
        Post("auth/register");
        Policies(PolicyNames.OnlyAdmins);
    }

    public override async Task<ErrorOr<RegisterUserResponse>> ExecuteAsync(RegisterUserRequest req,
        CancellationToken ct)
    {
        return (await appUserRepository.CreateAsync(Email.From(req.Email), req.RoleId, ct))
            .MapValue(v => new RegisterUserResponse(v));
    }
}
