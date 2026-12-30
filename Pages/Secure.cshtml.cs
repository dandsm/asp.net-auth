using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DotnetAuthenticationDemo.Pages;

public class SecureModel : PageModel
{
    public IActionResult OnGet()
    {
        if (User.Identity is null || !User.Identity.IsAuthenticated)
        {
            return RedirectToPage("/AccessDenied");
        }

        return Page();
    }
}
