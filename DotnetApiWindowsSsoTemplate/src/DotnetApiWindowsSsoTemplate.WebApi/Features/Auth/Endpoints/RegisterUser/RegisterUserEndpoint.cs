using DotnetApiWindowsSsoTemplate.Application.Users.RegisterUser;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Endpoints.RegisterUser;

public sealed class RegisterUserEndpoint(RegisterUserHandler handler) : Endpoint<RegisterUserRequest, ErrorOr<RegisterUserResponse>>
{
    public override void Configure() { Post("auth/register"); Policies(PolicyNames.OnlyAdmins); }
    public override async Task<ErrorOr<RegisterUserResponse>> ExecuteAsync(RegisterUserRequest req, CancellationToken ct)
    {
        var result = await handler.HandleAsync(new RegisterUserCommand(req.Email, req.RoleId), ct);
        return result.IsError ? result.Errors : new RegisterUserResponse(result.Value);
    }
}
