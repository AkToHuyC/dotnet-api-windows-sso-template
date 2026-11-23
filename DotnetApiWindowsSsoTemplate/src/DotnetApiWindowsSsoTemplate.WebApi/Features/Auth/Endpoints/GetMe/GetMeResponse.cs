namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Endpoints.GetMe;

public record GetMeRoleResponse(Guid Id, string Name, bool IsAdmin, bool CanModifyData);

public record GetMeResponse(Guid Id, string Name, string Email, Guid RoleId, GetMeRoleResponse Role);
