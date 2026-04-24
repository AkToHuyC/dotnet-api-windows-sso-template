using System.Text.RegularExpressions;
using ErrorOr;
using ValueOf;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

public partial class Email : ValueOf<string, Email>
{
    private const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    [GeneratedRegex(EmailPattern, RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();

    protected override void Validate()
    {
        var email = Value.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email must not be empty.", nameof(Email));

        if (!EmailRegex().IsMatch(email))
            throw new ArgumentException("Invalid email format.", nameof(Email));

        Value = email;
    }

    public static ErrorOr<Success> Validate(string email)
    {
        var errors = new List<Error>();

        var normalized = email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(normalized))
            errors.Add(Error.Validation(nameof(Email), "Email must not be empty."));
        else if (!EmailRegex().IsMatch(normalized))
            errors.Add(Error.Validation(nameof(Email), "Invalid email format."));

        return errors.Count > 0
            ? ErrorOr<Success>.From(errors)
            : Result.Success;
    }

    public override string ToString() => Value;
}