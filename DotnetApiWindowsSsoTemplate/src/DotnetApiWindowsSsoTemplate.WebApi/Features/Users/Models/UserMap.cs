using System.Security.Principal;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Users.Models;

public record UserMap(SecurityIdentifier Sid, Guid Id);