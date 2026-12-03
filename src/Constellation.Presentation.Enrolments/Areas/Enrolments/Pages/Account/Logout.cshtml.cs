namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages.Account;

using Application.Domains.EnrolmentContext.Helpers;
using Application.Models.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

[Authorize(Policy = AuthPolicies.IsEnrolmentsPortalUser)]
public class LogoutModel : PageModel
{
    public IActionResult OnGet() => RedirectToPage("/Account/Login", new { area = "Enrolments" });

    public async Task<IActionResult> OnPost()
    {
        await HttpContext.SignOutAsync(EnrolmentsIdentityConstants.AuthenticationScheme);
        return RedirectToPage("/Account/Login", new { area = "Enrolments" });
    }
}