using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.UpdateRole;

public class UpdateRoleRequestValidator : Validator<UpdateRoleRequest>
{
    public UpdateRoleRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name must not be empty.");
    }
}
