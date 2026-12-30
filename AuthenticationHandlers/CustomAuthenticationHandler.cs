using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace DotnetAuthenticationDemo.AuthenticationHandlers;

public class CustomAuthenticationHandler : SignInAuthenticationHandler<CustomAuthenticationOptions>
{
    private readonly ILogger<CustomAuthenticationHandler> _logger;

    public CustomAuthenticationHandler(
        IOptionsMonitor<CustomAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : base(options, logger, encoder)
    {
        _logger = logger.CreateLogger<CustomAuthenticationHandler>();
    }
    
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var path = Request.Path;
        _logger.LogInformation("Handling authentication for path: {Path}", path);

        var username = Request.Cookies[Options.CookieName];

        if (!string.IsNullOrEmpty(username))
        {
            List<Claim> claims =
            [
                new Claim("name", username)
            ];

            var identity = new ClaimsIdentity(
                claims: claims,
                authenticationType: "test",
                nameType: "name",
                roleType: "role");

            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(principal, "CustomAuthenticationHandler");

            _logger.LogInformation("Authentication ticket created for user: {Username}", username);
            
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }

        _logger.LogInformation("No authentication cookie found. Skipping authentication.");
        return Task.FromResult(AuthenticateResult.NoResult());
    }

    protected override Task HandleSignInAsync(ClaimsPrincipal user, AuthenticationProperties? properties)
    {
        var username = user.Identity?.Name ?? "Unknown";

        _logger.LogInformation("Signing in user: {Username}", username);
        
        Response.Cookies.Append(key: Options.CookieName, value: username, new CookieOptions { 
            HttpOnly = true,
            SameSite = SameSiteMode.Lax
        });

        Response.Redirect(Options.DefaultRedirectPath);

        _logger.LogInformation("User signed in and redirected to: {RedirectPath}", Options.DefaultRedirectPath);

        return Task.CompletedTask;
    }

    protected override Task HandleSignOutAsync(AuthenticationProperties? properties)
    {
        _logger.LogInformation("Signing out user.");

        Response.Cookies.Delete(Options.CookieName);

        Response.Redirect(Options.DefaultRedirectPath);

        _logger.LogInformation("User signed out and redirected to: {RedirectPath}", Options.DefaultRedirectPath);

        return Task.CompletedTask;
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties? properties)
    {
        _logger.LogInformation("Handling challenge. Redirecting to login path: {LoginPath}", Options.LoginPath);
        Response.Redirect(Options.LoginPath);
        return Task.CompletedTask;
    }

    protected override Task HandleForbiddenAsync(AuthenticationProperties? properties)
    {
        _logger.LogInformation("Handling forbidden. Redirecting to forbidden path: {ForbiddenPath}", Options.ForbiddenPath);
        Response.Redirect(Options.ForbiddenPath);
        return Task.CompletedTask;
    }
}
