using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DotnetAuthenticationDemo.Pages.AuthTest;

public class IndexModel : PageModel
{
    public bool IsAuthenticated { get; set; }
    public string? Username { get; set; }

    public void OnGet()
    {
        IsAuthenticated = User.Identity?.IsAuthenticated ?? false;
        Username = User.Identity?.Name ?? "Not authenticated";
    }
}