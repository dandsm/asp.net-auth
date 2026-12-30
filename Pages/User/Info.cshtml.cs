using System.Security.Claims;
using System.Security.Principal;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DotnetAuthenticationDemo.Pages.User;

public class InfoModel : PageModel
{
    public bool? IsAuthenticated { get; set; }

    public string? AuthenticationType { get; set; }

    public List<Claim> Claims { get; set; } = [];

    public string? Name { get; set; }

    public bool IsDeveloper { get; set; }

    public bool IsAdmin { get; set; }

    public string? DefaultNameClaimType { get; set; }

    public string? DefaultRoleClaimType { get; set; }

    public void OnGet()
    {
        // 1. Get the user (ClaimsPrincipal) from the HttpContext
        ClaimsPrincipal user = HttpContext.User;

        // 2. Get the Primary Identity of the user (there might be more than one)
        ClaimsIdentity? identity = user.Identity as ClaimsIdentity;

        // 3. Get IsAuthenticated
        IsAuthenticated = identity?.IsAuthenticated;

        // 4. Get AuthenticationType
        AuthenticationType = identity?.AuthenticationType;

        // 5. Get the claims from the user
        Claims = [.. user.Claims];

        // 6. Get the Name claim
        Name = user.Identity?.Name;

        // 7. Check if user has developer or admin role
        IsDeveloper = user.IsInRole("Developer");
        IsAdmin = user.IsInRole("Admin");

        // 8. Get the default claim types
        DefaultNameClaimType = identity?.NameClaimType;
        DefaultRoleClaimType = identity?.RoleClaimType;
    }
}