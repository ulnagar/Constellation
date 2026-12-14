namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages.Profile;

using Application.Common.PresentationModels;
using Application.Domains.EnrolmentContext.EnrolmentParent.Queries.GetParentDetailsByUserId;
using Application.Models.Auth;
using Application.Models.Identity.Errors;
using Core.Abstractions.Services;
using Core.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    public ParentDetailsResponse? Parent { get; set; }

    public async Task OnGet()
    {
        _logger.Information("Requested to retrieve parent details by user {User}", _currentUserService.UserName);

        Guid? userId = await _currentUserService.GetUserId();

        if (userId is null)
        {
            _logger
                .ForContext(nameof(Error), AuthErrors.UnknownUser, true)
                .Warning("Failed to retrieve parent details by user {User}", _currentUserService.UserName);

            ModalContent = ErrorDisplay.Create(AuthErrors.UnknownUser);

            return;
        }

        Result<ParentDetailsResponse> response = await _mediator.Send(new GetParentDetailsByUserIdQuery(userId.Value));

        if (response.IsFailure)
        {
            _logger
                .ForContext("User Id", userId)
                .ForContext(nameof(Error), response.Error, true)
                .Warning("Failed to retrieve parent details by user {User}", _currentUserService.UserName);

            ModalContent = ErrorDisplay.Create(response.Error);

            return;
        }

        Parent = response.Value;
    }
}