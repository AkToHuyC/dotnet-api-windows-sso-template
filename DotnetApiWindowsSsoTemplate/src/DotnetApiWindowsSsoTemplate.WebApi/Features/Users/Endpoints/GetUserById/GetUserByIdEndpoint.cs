using DotnetApiWindowsSsoTemplate.Application.Users.GetUserById;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUserById;

public sealed class GetUserByIdEndpoint(GetUserByIdHandler handler) : Endpoint<GetUserByIdRequest, ErrorOr<GetUserByIdResponse>>
{
    public override void Configure() { Get("users/{id:guid}"); }
    public override async Task<ErrorOr<GetUserByIdResponse>> ExecuteAsync(GetUserByIdRequest req, CancellationToken ct)
    {
        var result = await handler.HandleAsync(new GetUserByIdQuery(req.Id), ct);
        if (result.IsError) return result.Errors;
        var user = result.Value;
        return new GetUserByIdResponse(user.Id, user.Name, user.Email.ToString(), user.Role.Id);
    }
}
