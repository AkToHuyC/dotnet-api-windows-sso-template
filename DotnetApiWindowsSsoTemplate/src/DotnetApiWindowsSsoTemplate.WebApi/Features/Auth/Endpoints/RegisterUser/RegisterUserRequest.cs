namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Endpoints.RegisterUser;

public record RegisterUserRequest(string Email, Guid RoleId);