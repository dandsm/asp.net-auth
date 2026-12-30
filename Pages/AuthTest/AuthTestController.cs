using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace DotnetAuthenticationDemo.Pages.AuthTest;

[Route("AuthTest")]
public class AuthenticateUserController : ControllerBase
{
    private readonly ILogger<AuthenticateUserController> _logger;

    public AuthenticateUserController(ILogger<AuthenticateUserController> logger)
    {
        _logger = logger;
    }

    [HttpPost("ChallengeUser")]
    public async Task<IActionResult> ChallengeUserAsync()
    {
        _logger.LogInformation("Challenging user authentication.");

        // await HttpContext.ChallengeAsync();

        //return Empty;

        return Challenge();
    }

    [HttpPost("SignInUser")]
    public async Task<IActionResult> SignInUserAsync()
    {
        _logger.LogInformation("Signing in user.");

        // ClaimsPrincipal represents the current user and their claims
        List<Claim> claims = [
            new Claim("sub", "12345"),
            new Claim("name", "John Doe"),
            new Claim("email", "john.doe@example.com"),
            new Claim("role", "Developer"),
            new Claim("role", "Admin"),
            new Claim("role", "Sales"),
        ];

        ClaimsIdentity myIdentity = new(
            claims: claims,
            authenticationType: "pwd",
            nameType: "name",
            roleType: "role");

        ClaimsPrincipal myPrincipal = new(myIdentity);

        // await HttpContext.SignInAsync(myPrincipal);
        // return Empty;

        return SignIn(myPrincipal);
    }

    [HttpPost("AuthenticateUser")]
    public async Task<IActionResult> AuthenticateUserAsync()
    {
        _logger.LogInformation("Authenticating user.");

        await HttpContext.AuthenticateAsync();

        return Redirect("/");
    }

    [HttpPost("SignOutUser")]
    public async Task<IActionResult> SignOutUserAsync()
    {
        _logger.LogInformation("Signing out user.");

        // await HttpContext.SignOutAsync();
        // return Empty;

        return SignOut();
    }

    [HttpPost("Forbidden")]
    public async Task<IActionResult> ForbiddenAsync()
    {
        _logger.LogInformation("Access forbidden.");

        return Forbid();
    }

}
