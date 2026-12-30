using Microsoft.AspNetCore.Authentication;

namespace DotnetAuthenticationDemo.AuthenticationHandlers;

public class CustomAuthenticationOptions : AuthenticationSchemeOptions
{
    public static string DefaultAuthenticationScheme = "CustomAuthenticationHandler";

    public string LoginPath { get; set; } = "/User/Login";

    public string CookieName { get; set; } = "CustomAuthCookie";

    public string DefaultRedirectPath { get; set; } = "/";

    public string ForbiddenPath { get; set; } = "/AccessDenied";
}