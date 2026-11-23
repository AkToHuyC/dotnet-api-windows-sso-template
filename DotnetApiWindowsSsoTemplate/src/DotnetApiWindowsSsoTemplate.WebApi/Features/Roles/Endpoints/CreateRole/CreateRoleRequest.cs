namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.CreateRole;

public record CreateRoleRequest(string Name, bool IsAdmin = false, bool CanModifyData = false);
