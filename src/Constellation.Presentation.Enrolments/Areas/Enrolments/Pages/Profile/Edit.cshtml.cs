namespace Constellation.Presentation.Enrolments.Areas.Enrolments.Pages.Profile;

using Application.Domains.EnrolmentContext.EnrolmentParent.Commands.UpdateEnrolmentParent;
using Constellation.Application.Common.PresentationModels;
using Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Queries.GetParentDetailsByUserId;
using Constellation.Application.Models.Auth;
using Constellation.Application.Models.Identity.Errors;
using Constellation.Core.Abstractions.Services;
using Constellation.Core.Shared;
using Core.Models.EnrolmentContext.EnrolmentParent.Identifiers;
using Core.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Models;
using Presentation.Shared.Extensions;
using Serilog;

[Authorize(Policy = AuthPolicies.IsEnrolmentsPortalUser)]
public class EditModel : BasePageModel
{
    private readonly ISender _mediator;
    private readonly LinkGenerator _linkGenerator;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger _logger;

    public EditModel(
        ISender mediator,
        LinkGenerator linkGenerator,
        ICurrentUserService currentUserService,
        ILogger logger)
    {
        _mediator = mediator;
        _linkGenerator = linkGenerator;
        _currentUserService = currentUserService;
        _logger = logger
            .ForEnrolmentsPortal()
            .ForContext<EditModel>();
    }

    [BindProperty] public EnrolmentParentId ParentId { get; set; }
    [BindProperty] public string FirstName { get; set; } = string.Empty;
    [BindProperty] public string LastName { get; set; } = string.Empty;
    [BindProperty] public string Email { get; set; } = string.Empty;
    [BindProperty] public string Mobile { get; set; } = string.Empty;

    public async Task OnGet()
    {
        _logger.Information("Requested to retrieve parent details for edit by user {User}", _currentUserService.UserName);

        Guid? userId = await _currentUserService.GetUserId();

        if (userId is null)
        {
            _logger
                .ForContext(nameof(Error), AuthErrors.UnknownUser, true)
                .Warning("Failed to retrieve parent details for edit by user {User}", _currentUserService.UserName);

            ModalContent = ErrorDisplay.Create(AuthErrors.UnknownUser);

            return;
        }

        Result<ParentDetailsResponse> response = await _mediator.Send(new GetParentDetailsByUserIdQuery(userId.Value));

        if (response.IsFailure)
        {
            _logger
                .ForContext("User Id", userId)
                .ForContext(nameof(Error), response.Error, true)
                .Warning("Failed to retrieve parent details for edit by user {User}", _currentUserService.UserName);

            ModalContent = ErrorDisplay.Create(
                response.Error,
                _linkGenerator.GetPathByPage("/Profile/Index", values: new { area = "Enrolments" }));

            return;
        }

        ParentId = response.Value.ParentId;
        FirstName = response.Value.Name.FirstName;
        LastName = response.Value.Name.LastName;
        Email = response.Value.Email.ToString();
        Mobile = response.Value.PhoneNumber.ToString(PhoneNumber.Format.Mobile);
    }

    public async Task<IActionResult> OnPost()
    {
        if (string.IsNullOrWhiteSpace(FirstName))
            ModelState.AddModelError(nameof(FirstName), "You must specify a first name");

        if (string.IsNullOrWhiteSpace(LastName))
            ModelState.AddModelError(nameof(LastName), "You must specify a last name");

        if (string.IsNullOrWhiteSpace(Email))
            ModelState.AddModelError(nameof(Email), "You must specify an email address");

        Result<EmailAddress> emailAddress = EmailAddress.Create(Email);

        if (emailAddress.IsFailure)
            ModelState.AddModelError(nameof(Email), "You must specify a valid email address");

        Result<PhoneNumber> phoneNumber = PhoneNumber.Create(Mobile);

        if (!string.IsNullOrWhiteSpace(Mobile) && phoneNumber.IsFailure)
            ModelState.AddModelError(nameof(Mobile), "You must specify a valid mobile number");

        if (!ModelState.IsValid)
            return Page();

        UpdateEnrolmentParentCommand command = new(
            ParentId,
            FirstName,
            LastName,
            emailAddress.Value,
            phoneNumber.IsFailure ? PhoneNumber.Empty : phoneNumber.Value);

        var response = await _mediator.Send(command);


    }
}