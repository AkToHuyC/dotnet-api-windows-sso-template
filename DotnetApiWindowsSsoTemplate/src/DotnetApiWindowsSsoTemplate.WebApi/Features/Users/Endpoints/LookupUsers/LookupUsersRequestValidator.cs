using FastEndpoints;
using FluentValidation;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.LookupUsers;

public class LookupUsersRequestValidator : Validator<LookupUsersRequest>
{
    public LookupUsersRequestValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty()
            .MinimumLength(3);
    }
}