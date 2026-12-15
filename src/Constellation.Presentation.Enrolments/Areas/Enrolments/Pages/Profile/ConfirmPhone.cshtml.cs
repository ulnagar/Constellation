namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages.Profile;

using Application.Models.Auth;
using Constellation.Application.Common.PresentationModels;
using Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Queries.GetParentDetailsByUserId;
using Constellation.Application.Models.Identity.Errors;
using Constellation.Core.Shared;
using Core.Abstractions.Services;
using Core.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Models;
using Presentation.Shared.Extensions;
using Serilog;

[Authorize(Policy = AuthPolicies.IsEnrolmentsPortalUser)]
public class ConfirmPhoneModel : BasePageModel
{
    private readonly ISender _mediator;
    private readonly ICurrentUserService _currentUserService;
    private readonly LinkGenerator _linkGenerator;
    private readonly ILogger _logger;

    public ConfirmPhoneModel(
        ISender mediator,
        ICurrentUserService currentUserService,
        LinkGenerator linkGenerator,
        ILogger logger)
    {
        _mediator = mediator;
        _currentUserService = currentUserService;
        _linkGenerator = linkGenerator;
        _logger = logger
            .ForEnrolmentsPortal()
            .ForContext<ConfirmPhoneModel>();
    }

    public Guid? UserId { get; set; }
    public PhoneNumber PendingNumber { get; set; }
    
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

        UserId = response.Value.UserId;
        PendingNumber = response.Value.PendingPhone;
    }
}