namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.UpdateRole;

public record UpdateRoleRequest(Guid Id, string Name, bool? IsAdmin = null, bool? CanModifyData = null);
