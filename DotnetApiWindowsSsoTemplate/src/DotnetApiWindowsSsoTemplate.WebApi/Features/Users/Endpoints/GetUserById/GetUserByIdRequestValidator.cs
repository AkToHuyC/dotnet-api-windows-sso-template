using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUserById;

public class GetUserByIdRequestValidator : Validator<GetUserByIdRequest>
{
    public GetUserByIdRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
