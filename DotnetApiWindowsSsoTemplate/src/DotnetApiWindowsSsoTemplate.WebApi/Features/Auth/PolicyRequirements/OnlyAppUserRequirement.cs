using Microsoft.AspNetCore.Authorization;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.PolicyRequirements;

public sealed record OnlyAppUserRequirement : IAuthorizationRequirement;