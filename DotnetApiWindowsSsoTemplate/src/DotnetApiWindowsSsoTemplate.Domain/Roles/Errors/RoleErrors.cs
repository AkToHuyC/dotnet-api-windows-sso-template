using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Domain.Roles.Errors;

public static class RoleErrors
{
    public static Error NotFoundById(Guid id) =>
        Error.NotFound(code: "Role.NotFound", description: $"Role with id '{id}' was not found.");

    public static Error NameIsEmpty() =>
        Error.Validation(code: "Role.Name.Empty", description: "Role name must not be empty.");

    public static Error NameAlreadyExists(string name) =>
        Error.Conflict(code: "Role.Name.Conflict", description: $"Role with name '{name}' already exists.");

    public static Error CannotRemoveAdminFromCurrentRole() =>
        Error.Forbidden(code: "Role.SelfDemotion", description: "You cannot remove admin rights from your own role.");

    public static Error CannotDeleteCurrentRole() =>
        Error.Forbidden(code: "Role.SelfDelete", description: "You cannot delete your current role.");

    public static Error DatabaseOperationFailed(string operation, Exception ex) =>
        Error.Unexpected(code: "Role.DatabaseError",
            description: $"Database operation '{operation}' failed. {ex.Message}");

    public static Error CannotDeleteInUse(Guid id) =>
        Error.Conflict(
            code: "Role.Delete.InUse",
            description: $"Роль с Id='{id}' используется пользователями и не может быть удалена.");

}
