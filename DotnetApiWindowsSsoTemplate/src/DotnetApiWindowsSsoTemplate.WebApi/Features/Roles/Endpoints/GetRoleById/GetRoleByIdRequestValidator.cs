using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Endpoints.GetRoleById;

public class GetRoleByIdRequestValidator : Validator<GetRoleByIdRequest>
{
    public GetRoleByIdRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}