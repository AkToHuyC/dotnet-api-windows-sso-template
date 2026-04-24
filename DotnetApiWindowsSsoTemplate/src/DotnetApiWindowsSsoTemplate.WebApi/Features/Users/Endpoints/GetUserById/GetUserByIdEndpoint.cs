using DotnetApiWindowsSsoTemplate.WebApi.Common.Extensions;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Repositories.Contracts;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.GetUserById;

public class GetUserByIdEndpoint(IAppUserRepository appUserRepository)
    : Endpoint<GetUserByIdRequest, ErrorOr<GetUserByIdResponse>>
{
    public override void Configure()
    {
        Get("users/{id:guid}");
    }

    public override async Task<ErrorOr<GetUserByIdResponse>> ExecuteAsync(GetUserByIdRequest req, CancellationToken ct)
    {
        return (await appUserRepository.GetByIdAsync(req.Id, ct))
            .MapValue(v => new GetUserByIdResponse(v.Id, v.Name, v.Email.ToString(), v.Role.Id));
    }
}
