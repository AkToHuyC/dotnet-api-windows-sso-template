using System.Security.Principal;

namespace DotnetApiWindowsSsoTemplate.Domain.Users;

public record UserMap(SecurityIdentifier Sid, Guid Id);