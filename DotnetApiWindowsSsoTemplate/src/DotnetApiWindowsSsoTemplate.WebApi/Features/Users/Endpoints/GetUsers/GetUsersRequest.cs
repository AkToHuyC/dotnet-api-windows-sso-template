namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUsers;

public sealed record GetUsersRequest(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    Guid? RoleId = null);
