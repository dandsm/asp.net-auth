using Microsoft.AspNetCore.Authentication;

namespace DotnetAuthenticationDemo.AuthenticationHandlers;

public static class CustomAuthenticationBuilderExtensions
{
    public static AuthenticationBuilder AddCustomAuthentication(
        this AuthenticationBuilder builder,
        string authenticationScheme,
        string? displayName = null,
        Action<CustomAuthenticationOptions>? configureOptions = null)
    {
        return builder.AddScheme<CustomAuthenticationOptions, CustomAuthenticationHandler>(
            authenticationScheme,
            displayName,
            configureOptions);
    }
}