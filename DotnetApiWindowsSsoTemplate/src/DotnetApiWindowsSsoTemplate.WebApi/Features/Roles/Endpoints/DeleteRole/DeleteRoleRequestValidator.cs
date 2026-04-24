using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.DeleteRole;

public class DeleteRoleRequestValidator : Validator<DeleteRoleRequest>
{
    public DeleteRoleRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
