namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUserById;

public record GetUserByIdResponse(Guid Id, string Name, string Email, Guid RoleId);