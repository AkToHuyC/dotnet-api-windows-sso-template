using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Roles.Models;
using DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Models;

public sealed record UserContext(SecurityIdentifier Sid, AppUser? AppUser)
{
    public Guid? Id => AppUser?.Id;
    public Role? Role => AppUser?.Role;
    public bool IsAppUser => AppUser is not null;
}
