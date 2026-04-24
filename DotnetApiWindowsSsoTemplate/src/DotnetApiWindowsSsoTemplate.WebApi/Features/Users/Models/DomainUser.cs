using System.Security.Principal;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

public class DomainUser
{
    public required SecurityIdentifier Sid { get; set; }
    public required string Name { get; set; }
    public required Email Email { get; set; }
}