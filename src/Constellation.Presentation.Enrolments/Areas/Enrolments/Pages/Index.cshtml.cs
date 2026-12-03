namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages;

using Application.Models.Auth;
using Constellation.Application.Domains.EnrolmentContext.Applications.Queries.GetApplicationsForUser;
using Constellation.Presentation.Enrolments.Areas.Enrolments.Models;
using Core.Abstractions.Services;
using Core.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;

[Authorize(Policy = AuthPolicies.IsEnrolmentsPortalUser)]
public class IndexModel : BasePageModel
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;

    public IndexModel(
        ISender mediator,
        ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
    }

    public List<StudentApplicationSummaryResponse> Applications { get; set; } = [];    

    public async Task OnGet()
    {
        Guid? userId = await _currentUserService.GetUserId();

        if (userId is null)
            return;

        Result<List<StudentApplicationSummaryResponse>> result = await _mediator.Send(new GetApplicationsForUserQuery(userId.Value));

        if (result.IsFailure)
        {
            return;
        }

        Applications = result.Value;
    }
}