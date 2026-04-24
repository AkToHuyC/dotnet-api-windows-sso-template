using DotnetApiWindowsSsoTemplate.WebApi.Common.Endpoints.Extensions;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;
using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Endpoints.RegisterUser;

public class RegisterUserRequestValidator : Validator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .ValidatedBy(Email.Validate, defaultCode: "Email", defaultMessage: "Invalid email.");

        RuleFor(x => x.RoleId)
            .NotEmpty()
            .WithMessage("RoleId must not be empty.");
    }
}