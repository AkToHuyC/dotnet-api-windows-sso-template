using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Errors;

public static class DomainUserErrors
{
     public static Error NotFoundBySid(SecurityIdentifier sid) =>
        Error.NotFound(
            code: "DomainUser.NotFoundBySid",
            description: $"Пользователь с SID '{sid.Value}' не найден в каталоге.");

    public static Error NotFoundByEmail(Email email) =>
        Error.NotFound(
            code: "DomainUser.NotFoundByEmail",
            description: $"Пользователь с e-mail '{email.Value}' не найден в каталоге.");

    public static Error LookupNoResults(string query) =>
        Error.NotFound(
            code: "DomainUser.LookupNoResults",
            description: $"По запросу '{query}' пользователи не найдены.");
    
    public static Error EmptyQuery() =>
        Error.Validation(
            code: "DomainUser.EmptyQuery",
            description: "Запрос на поиск пуст. Укажите часть имени или адрес электронной почты.");

    public static Error InvalidEmailFormat(string raw) =>
        Error.Validation(
            code: "DomainUser.InvalidEmailFormat",
            description: $"Некорректный формат e-mail: '{raw}'.");
    
    public static Error MissingAttribute(string attribute) =>
        Error.Failure(
            code: "DomainUser.MissingAttribute",
            description: $"В записи каталога отсутствует обязательный атрибут '{attribute}'.");

    public static Error EmptyAttribute(string attribute) =>
        Error.Failure(
            code: "DomainUser.EmptyAttribute",
            description: $"Атрибут '{attribute}' присутствует, но не содержит значений.");

    public static Error AttributeCastFailed(string attribute, Type targetType, Exception? ex = null) =>
        Error.Failure(
            code: "DomainUser.AttributeCastFailed",
            description: $"Не удалось привести значение атрибута '{attribute}' к типу {targetType.Name}. {(ex is null ? "" : ex.Message)}");

    public static Error UnexpectedSearchResultType(string? actualType) =>
        Error.Failure(
            code: "DomainUser.UnexpectedSearchResultType",
            description: $"Ожидался тип SearchResult, получено: '{actualType ?? "unknown"}'.");

    public static Error MappingFailed() =>
        Error.Failure(
            code: "DomainUser.MappingFailed",
            description: "Не удалось сопоставить запись каталога с доменной моделью пользователя.");

    public static Error PartialLookupFailed(int total, int failed) =>
        Error.Failure(
            code: "DomainUser.PartialLookupFailed",
            description: $"Найдены записи: {total}. Ошибок преобразования: {failed}. Вернутся только успешно сопоставленные пользователи.");

    public static Error DirectoryOperationFailed(string operation, Exception ex) =>
        Error.Failure(
            code: "DomainUser.DirectoryOperationFailed",
            description: $"Ошибка при операции каталога '{operation}': {ex.Message}");

    public static Error DirectoryOperationTimedOut(string operation) =>
        Error.Failure(
            code: "DomainUser.DirectoryOperationTimedOut",
            description: $"Операция каталога '{operation}' превысила допустимое время ожидания.");
}
