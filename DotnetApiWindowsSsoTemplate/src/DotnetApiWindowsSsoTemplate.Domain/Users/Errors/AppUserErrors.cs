using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Domain.Users;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.Domain.Users.Errors;

public static class AppUserErrors
{
    public static Error CannotChangeOwnRole() =>
        Error.Forbidden(code: "Users.ChangeOwnRole", description: "User cannot change their own role.");

    public static Error CannotDeleteSelf() =>
        Error.Forbidden(code: "Users.DeleteSelf", description: "User cannot delete their own access.");

    public static Error NotFoundById(Guid id) =>
        Error.NotFound(
            code: "AppUser.NotFoundById",
            description: $"Пользователь с Id '{id}' не найден.");
    
    public static Error NotFoundBySid(SecurityIdentifier sid) =>
        Error.NotFound(
            code: "AppUser.NotFoundBySid",
            description: $"Пользователь с SID '{sid.Value}' не найден.");

    public static Error DomainUserNotFoundByEmail(Email email) =>
        Error.NotFound(
            code: "AppUser.DomainUserNotFoundByEmail",
            description:
            $"Не удалось создать пользователя: доменный пользователь с e-mail '{email.Value}' не найден в каталоге.");

    public static Error DomainLookupFailed(string operation, string details) =>
        Error.Failure(
            code: "AppUser.DomainLookupFailed",
            description: $"Ошибка обращения к каталогу при операции '{operation}': {details}");

    public static Error DatabaseOperationFailed(string operation, Exception ex) =>
        Error.Failure(
            code: "AppUser.DatabaseOperationFailed",
            description: $"Ошибка базы данных при операции '{operation}': {ex.Message}");

    public static Error MappingNotFoundByUserId(Guid id) =>
        Error.NotFound(code: "AppUser.MappingNotFound", description: "Связь с доменным пользователем не найдена.");

    public static Error DomainUserNotFoundBySid(SecurityIdentifier sid) =>
        Error.NotFound(code: "AppUser.DomainUserNotFound", description: "Доменный пользователь не найден.");

    public static Error AlreadyMapped(SecurityIdentifier sid) =>
        Error.Conflict(
            code: "AppUser.AlreadyMapped",
            description: $"SID пользователя '{sid.Value}' уже зарегистрирован.");
}
