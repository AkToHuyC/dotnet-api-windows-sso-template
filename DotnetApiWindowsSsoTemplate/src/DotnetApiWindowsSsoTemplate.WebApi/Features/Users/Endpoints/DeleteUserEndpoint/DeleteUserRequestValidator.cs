using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.DeleteUserEndpoint;

public class DeleteUserRequestValidator : Validator<DeleteUserRequest>
{
    public DeleteUserRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
