using ErrorOr;
using FluentValidation;
using FluentValidation.Results;

namespace DotnetApiWindowsSsoTemplate.WebApi.Common.Endpoints.Extensions;

public static class RuleBuilderErrorOrExtensions
{
    public static IRuleBuilderOptionsConditions<T, string> ValidatedBy<T>(
        this IRuleBuilder<T, string> rule,
        Func<string, ErrorOr<Success>> validate,
        string? defaultCode = null,
        string? defaultMessage = null)
    {
        return rule.Custom((value, ctx) =>
        {
            var res = validate(value ?? string.Empty);
            if (!res.IsError) return;

            foreach (var e in res.Errors.Where(e => e.Type == ErrorType.Validation))
            {
                var message = string.IsNullOrWhiteSpace(e.Description)
                    ? (defaultMessage ?? "Invalid value.")
                    : e.Description;

                var code = string.IsNullOrWhiteSpace(e.Code)
                    ? (defaultCode ?? ctx.PropertyPath)
                    : e.Code;

                ctx.AddFailure(new ValidationFailure(ctx.PropertyPath, message) { ErrorCode = code });
            }
        });
    }
}
