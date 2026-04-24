using System.Security.Principal;
using ErrorOr;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Errors;

public static class DomainAppUserMapErrors
{
    public static Error NotFoundBySid(SecurityIdentifier sid) =>
        Error.NotFound(code: "UserMap.NotFoundBySid", description: "Пользователь не найден.");

    public static Error NotFoundById(Guid id) =>
        Error.NotFound(code: "UserMap.NotFoundById", description: "Пользователь не найден.");

    public static Error DatabaseFailure() =>
        Error.Failure(code: "UserMap.DatabaseFailure", description: "Ошибка доступа к базе данных.");
}