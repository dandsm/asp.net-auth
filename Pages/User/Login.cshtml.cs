using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DotnetAuthenticationDemo.Pages.User;

public class LoginModel : PageModel
{
    [BindProperty]
    public string UserName { get; set; } = "bob";
    
    [BindProperty]
    public string Password { get; set; } = "bob";
    
    [BindProperty]
    public string ReturnUrl { get; set; } = "";

    public void OnGet()
    {
    }

    public void OnPost()
    {
    }
}