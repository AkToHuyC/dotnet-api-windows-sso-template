namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUsers;

public sealed record GetUsersItemResponse(Guid Id, string Name, string Email, Guid RoleId);

public sealed record GetUsersResponse(
    IReadOnlyList<GetUsersItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
