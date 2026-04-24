using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUsers;

public class GetUsersEndpoint(
    IAppUserRepository appUserRepository)
    : Endpoint<GetUsersRequest, ErrorOr<GetUsersResponse>>
{
    public override void Configure()
    {
        Get("users");
    }

    public override async Task<ErrorOr<GetUsersResponse>> ExecuteAsync(GetUsersRequest req, CancellationToken ct)
    {
        var errorOrPage = await appUserRepository.GetPageAsync(
            new AppUserListQuery(req.Page, req.PageSize, req.Search, req.RoleId),
            ct);

        if (errorOrPage.IsError)
            return errorOrPage.Errors;

        var page = errorOrPage.Value;
        var response = new GetUsersResponse(
            Items: page.Items
                .Select(u => new GetUsersItemResponse(
                    u.Id,
                    u.Name,
                    u.Email.ToString(),
                    u.RoleId))
                .ToList(),
            Page: req.Page,
            PageSize: req.PageSize,
            TotalCount: page.TotalCount,
            TotalPages: page.TotalCount == 0
                ? 0
                : (int)Math.Ceiling(page.TotalCount / (double)req.PageSize));

        return response;
    }
}
