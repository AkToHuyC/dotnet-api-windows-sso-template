using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Errors;

public static class RoleErrors
{
    public static Error NotFoundById(Guid id) =>
        Error.NotFound(code: "Role.NotFound", description: $"Role with id '{id}' was not found.");

    public static Error NameIsEmpty() =>
        Error.Validation(code: "Role.Name.Empty", description: "Role name must not be empty.");

    public static Error NameAlreadyExists(string name) =>
        Error.Conflict(code: "Role.Name.Conflict", description: $"Role with name '{name}' already exists.");

    public static Error DatabaseOperationFailed(string operation, Exception ex) =>
        Error.Unexpected(code: "Role.DatabaseError",
            description: $"Database operation '{operation}' failed. {ex.Message}");

    public static Error CannotDeleteInUse(Guid id) =>
        Error.Conflict(
            code: "Role.Delete.InUse",
            description: $"Роль с Id='{id}' используется пользователями и не может быть удалена.");

    public static Error LabelNotFound(Guid labelId) =>
        Error.NotFound(code: "Role.Label.NotFound",
            description: $"Label with id '{labelId}' was not found.");

    public static Error LabelAlreadyAttached(Guid roleId, Guid labelId) =>
        Error.Validation(
            code: "Role.Label.AlreadyAttached",
            description: $"Label '{labelId}' is already attached to role '{roleId}'.");

    public static Error LabelNotAttached(Guid roleId, Guid labelId) =>
        Error.Validation(
            code: "Role.Label.NotAttached",
            description: $"Label '{labelId}' is not attached to role '{roleId}'.");
}
