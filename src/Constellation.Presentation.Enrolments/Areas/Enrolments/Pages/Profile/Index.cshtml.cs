namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages.Profile;

using Application.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;

[Authorize(Policy = AuthPolicies.IsEnrolmentsPortalUser)]
public class IndexModel : BasePageModel
{
    public IndexModel()
    {
        
    }

    public async Task OnGet()
    {
    }
}