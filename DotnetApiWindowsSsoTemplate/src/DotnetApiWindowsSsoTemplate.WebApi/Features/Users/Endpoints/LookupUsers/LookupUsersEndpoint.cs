using DotnetApiWindowsSsoTemplate.Application.Users.LookupUsers;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;
using ErrorOr;
using FastEndpoints;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Endpoints.LookupUsers;

public sealed class LookupUsersEndpoint(LookupUsersHandler handler) : Endpoint<LookupUsersRequest, ErrorOr<IEnumerable<LookupUsersResponse>>>
{
    public override void Configure() { Get("users/lookup"); Policies(PolicyNames.OnlyAdmins); }
    public override Task<ErrorOr<IEnumerable<LookupUsersResponse>>> ExecuteAsync(LookupUsersRequest req, CancellationToken ct)
    {
        var result = handler.Handle(new LookupUsersQuery(req.Query));
        if (result.IsError) return Task.FromResult<ErrorOr<IEnumerable<LookupUsersResponse>>>(result.Errors);
        return Task.FromResult<ErrorOr<IEnumerable<LookupUsersResponse>>>(
            result.Value.Select(u => new LookupUsersResponse(u.Name, u.Email.ToString())).ToList());
    }
}
