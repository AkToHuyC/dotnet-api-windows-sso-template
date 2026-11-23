using DotnetApiWindowsSsoTemplate.Application.Roles.GetRoles;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.GetRoles;

public sealed class GetRolesEndpoint(GetRolesHandler handler) : EndpointWithoutRequest<ErrorOr<IEnumerable<GetRolesResponse>>>
{
    public override void Configure() { Get("roles"); Policies(PolicyNames.OnlyAdmins); }
    public override async Task<ErrorOr<IEnumerable<GetRolesResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var result = await handler.HandleAsync(ct);
        if (result.IsError) return result.Errors;
        return result.Value.Select(x => new GetRolesResponse(x.Id, x.Name, x.IsAdmin, x.CanModifyData)).ToList();
    }
}
