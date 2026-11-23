using DotnetApiWindowsSsoTemplate.Infrastructure.Users.Options;
using System.Security.Claims;
using System.Security.Principal;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace DotnetApiWindowsSsoTemplate.WebApi.Features.Auth.Dev;

public sealed class DevAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IOptions<DevAuthOptions> devAuthOptions,
    IWebHostEnvironment env)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var devAuth = devAuthOptions.Value;

        if (!env.IsDevelopment())
            return Task.FromResult(AuthenticateResult.Fail("Dev auth is allowed only in Development."));

        if (!devAuth.Enabled)
            return Task.FromResult(AuthenticateResult.NoResult());

        SecurityIdentifier sid;
        try
        {
            sid = new SecurityIdentifier(devAuth.Sid);
        }
        catch (Exception ex)
        {
            return Task.FromResult(AuthenticateResult.Fail($"Invalid DevAuth SID: {ex.Message}"));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.PrimarySid, sid.Value),
            new(ClaimTypes.Name, devAuth.Name),
            new(ClaimTypes.Email, devAuth.Email)
        };

        var identity = new ClaimsIdentity(claims, DevAuthenticationDefaults.Scheme);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, DevAuthenticationDefaults.Scheme);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    }

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    }
}
