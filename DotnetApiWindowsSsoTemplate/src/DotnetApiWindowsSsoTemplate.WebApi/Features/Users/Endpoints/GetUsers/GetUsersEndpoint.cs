using DotnetApiWindowsSsoTemplate.Application.Users.GetUsers;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUsers;

public sealed class GetUsersEndpoint(GetUsersHandler handler) : Endpoint<GetUsersRequest, ErrorOr<GetUsersResponse>>
{
    public override void Configure() { Get("users"); }
    public override async Task<ErrorOr<GetUsersResponse>> ExecuteAsync(GetUsersRequest req, CancellationToken ct)
    {
        var result = await handler.HandleAsync(new GetUsersQuery(req.Page, req.PageSize, req.Search, req.RoleId), ct);
        if (result.IsError) return result.Errors;
        var page = result.Value;
        var pageSize = Math.Clamp(req.PageSize, 1, 100);
        return new GetUsersResponse(
            page.Items.Select(u => new GetUsersItemResponse(u.Id, u.Name, u.Email.ToString(), u.RoleId)).ToList(),
            Math.Max(1, req.Page), pageSize, page.TotalCount,
            page.TotalCount == 0 ? 0 : (int)Math.Ceiling(page.TotalCount / (double)pageSize));
    }
}
