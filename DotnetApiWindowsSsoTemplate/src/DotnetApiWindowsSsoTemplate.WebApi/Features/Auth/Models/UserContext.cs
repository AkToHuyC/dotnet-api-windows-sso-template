using System.Security.Principal;
using DotnetApiWindowsSsoTemplate.Domain.Roles;
using DotnetApiWindowsSsoTemplate.Domain.Users;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Models;

public sealed record UserContext(SecurityIdentifier Sid, AppUser? AppUser)
{
    public Guid? Id => AppUser?.Id;
    public Role? Role => AppUser?.Role;
    public bool IsAppUser => AppUser is not null;
}
