namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.GetRoleById;

public record GetRoleByIdResponse(Guid Id, string Name, bool IsAdmin, bool CanModifyData);