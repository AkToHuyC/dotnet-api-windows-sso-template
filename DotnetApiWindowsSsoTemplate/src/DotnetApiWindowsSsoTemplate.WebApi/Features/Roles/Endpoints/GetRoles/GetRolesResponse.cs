namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.GetRoles;

public record GetRolesResponse(Guid Id, string Name, bool IsAdmin, bool CanModifyData);
