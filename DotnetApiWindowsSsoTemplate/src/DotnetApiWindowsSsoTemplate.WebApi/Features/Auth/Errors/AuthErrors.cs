using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Errors;

public static class AuthErrors
{
    public static Error Unauthorized() =>
        Error.Unauthorized(code: "Auth.Unauthorized", description: "Пользователь не аутентифицирован.");

    public static Error NotMapped() =>
        Error.NotFound(code: "Auth.NotMapped", description: "Пользователь приложения не найден.");

    public static Error UserContextIsMissing() =>
        Error.Unauthorized(
            code: "Auth.UserContext.Missing",
            description: "User context is not available for current request.");

    public static Error UserRoleIsMissing(Guid userId) =>
        Error.Unauthorized(
            code: "Auth.UserRole.Missing",
            description: $"Role for user '{userId}' is not available.");

    public static Error AccessDeniedByLabels() =>
        Error.Forbidden(
            code: "Auth.AccessDenied.ByLabels",
            description: "User has no labels matching the template labels.");

    public static Error DatabaseOperationFailed(string operation, Exception ex) =>
        Error.Unexpected(
            code: "Auth.DatabaseError",
            description: $"Database operation '{operation}' failed. {ex.Message}");
    
    public static Error NotAppUser() =>
        Error.Unauthorized(
            code: "Auth.NotAppUser",
            description: "Current user is not a registered application user.");
}