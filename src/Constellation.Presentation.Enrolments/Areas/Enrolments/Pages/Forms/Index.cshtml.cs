namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages.Forms;

using Application.Models.Auth;
using Core.Abstractions.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Models;
using Presentation.Shared.Extensions;
using Serilog;

[Authorize(Policy = AuthPolicies.IsEnrolmentsPortalUser)]
public class IndexModel : BasePageModel
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger _logger;

    public IndexModel(
        ISender mediator,
        ICurrentUserService currentUserService,
        ILogger logger)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
        _logger = logger
            .ForEnrolmentsPortal()
            .ForContext<IndexModel>();
    }

    public async Task OnGet()
    {
        // Find all available forms for the parent and show a list
    }
}