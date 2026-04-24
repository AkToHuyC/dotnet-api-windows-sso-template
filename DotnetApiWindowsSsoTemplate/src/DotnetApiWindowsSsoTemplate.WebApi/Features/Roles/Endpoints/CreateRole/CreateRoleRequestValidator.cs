using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.CreateRole;

public class CreateRoleRequestValidator : Validator<CreateRoleRequest>
{
    public CreateRoleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name must not be empty.");
    }
}
