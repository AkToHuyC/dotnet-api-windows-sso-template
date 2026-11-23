using DotnetApiWindowsSsoTemplate.Application.Roles.GetRoleById;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.GetRoleById;

public sealed class GetRoleByIdEndpoint(GetRoleByIdHandler handler) : Endpoint<GetRoleByIdRequest, ErrorOr<GetRoleByIdResponse>>
{
    public override void Configure() { Get("roles/{id:guid}"); Policies(PolicyNames.OnlyAdmins); }
    public override async Task<ErrorOr<GetRoleByIdResponse>> ExecuteAsync(GetRoleByIdRequest req, CancellationToken ct)
    {
        var result = await handler.HandleAsync(new GetRoleByIdQuery(req.Id), ct);
        if (result.IsError) return result.Errors;
        var role = result.Value;
        return new GetRoleByIdResponse(role.Id, role.Name, role.IsAdmin, role.CanModifyData);
    }
}
