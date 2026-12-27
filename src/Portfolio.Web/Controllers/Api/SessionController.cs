using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Portfolio.Web.Models;
using Portfolio.Web.Services;

namespace Portfolio.Web.Controllers.Api;

[ApiController]
[Route("api/session")]
public class SessionController(
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn,
    SetupCode setupCode,
    IAntiforgery antiforgery) : ControllerBase
{
    [HttpGet]
    public async Task<SessionDto> Get(CancellationToken cancellation)
    {
        Response.Headers.CacheControl = "no-store";
        var token = antiforgery.GetAndStoreTokens(HttpContext).RequestToken!;
        return new SessionDto(
            User.IsOwner(),
            User.Identity?.Name,
            NeedsSetup: !await users.Users.AnyAsync(cancellation),
            token);
    }

    [HttpPost]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> SignIn(LoginInput input)
    {
        var result = await signIn.PasswordSignInAsync(input.Email.Trim(), input.Password, input.RememberMe, lockoutOnFailure: true);

        return result.Succeeded
            ? NoContent()
            : Problem(statusCode: 401, title: "The email or password is wrong. After five wrong tries the account is locked for 15 minutes.");
    }

    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> LogOut()
    {
        await signIn.SignOutAsync();
        return NoContent();
    }

    [HttpPost("setup")]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> Setup(SetupInput input, CancellationToken cancellation)
    {
        if (await users.Users.AnyAsync(cancellation))
        {
            return Problem(statusCode: 409, title: "This site already has an owner. Sign in instead.");
        }

        if (!setupCode.Matches(input.Code))
        {
            ModelState.AddModelError("code", "This is not the code from the server window.");
            return ValidationProblem();
        }

        var email = input.Email.Trim();
        var owner = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var created = await users.CreateAsync(owner, input.Password);
        if (!created.Succeeded)
        {
            AddErrors(created, "password");
            return ValidationProblem();
        }

        await signIn.SignInAsync(owner, isPersistent: false);
        return NoContent();
    }

    [HttpPut("password")]
    [Authorize]
    [EnableRateLimiting(RateLimits.Login)]
    public async Task<IActionResult> ChangePassword(PasswordInput input)
    {
        var owner = await users.GetUserAsync(User);
        if (owner is null)
        {
            return Unauthorized();
        }

        var changed = await users.ChangePasswordAsync(owner, input.CurrentPassword, input.NewPassword);
        if (!changed.Succeeded)
        {
            var wrongCurrent = changed.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch));
            AddErrors(changed, wrongCurrent ? "currentPassword" : "newPassword");
            return ValidationProblem();
        }

        await signIn.RefreshSignInAsync(owner);
        return NoContent();
    }

    private void AddErrors(IdentityResult result, string field)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(field, error.Description);
        }
    }
}
