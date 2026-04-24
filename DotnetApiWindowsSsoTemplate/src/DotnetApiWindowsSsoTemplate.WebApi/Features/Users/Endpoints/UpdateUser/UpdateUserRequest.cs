namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.UpdateUser;

public record UpdateUserRequest(Guid Id, Guid RoleId);