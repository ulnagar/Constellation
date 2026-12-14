namespace Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Commands.UpdateEnrolmentParent;

using Abstractions.Messaging;
using Core.Models.EnrolmentContext.EnrolmentParent.Errors;
using Core.Models.EnrolmentContext.EnrolmentParent.Repositories;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Core.Models.EnrolmentContext.EnrolmentUser.Errors;
using Core.Shared;
using Core.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Serilog;

internal sealed class UpdateEnrolmentParentCommandHandler
    : ICommandHandler<UpdateEnrolmentParentCommand>
{
    private readonly IEnrolmentParentRepository _parentRepository;
    private readonly UserManager<EnrolmentUser> _userManager;
    private readonly ILogger _logger;

    public UpdateEnrolmentParentCommandHandler(
        IEnrolmentParentRepository parentRepository,
        UserManager<EnrolmentUser> userManager,
        ILogger logger)
    {
        _parentRepository = parentRepository;
        _userManager = userManager;
        _logger = logger
            .ForContext<UpdateEnrolmentParentCommandHandler>();
    }

    public async Task<Result> Handle(UpdateEnrolmentParentCommand request, CancellationToken cancellationToken)
    {
        var parent = await _parentRepository.GetById(request.ParentId, cancellationToken);

        if (parent is null)
        {
            _logger
                .ForContext(nameof(UpdateEnrolmentParentCommand), request, true)
                .ForContext(nameof(Error), EnrolmentParentErrors.NotFound(request.ParentId), true)
                .Warning("Failed to update enrolment parent");

            return Result.Failure(EnrolmentParentErrors.NotFound(request.ParentId));
        }

        if (parent.EnrolmentUserId.HasValue)
        {
            var user = await _userManager.FindByIdAsync(parent.EnrolmentUserId.Value.ToString());

            if (user is null)
            {
                _logger
                    .ForContext(nameof(UpdateEnrolmentParentCommand), request, true)
                    .ForContext(nameof(Error), EnrolmentUserErrors.NotFound(parent.EnrolmentUserId.Value), true)
                    .Warning("Failed to update enrolment parent");

                return Result.Failure(EnrolmentUserErrors.NotFound(parent.EnrolmentUserId.Value));
            }

            if (parent.Email != request.Email)
            {
                // Start email update process for account

                Result emailChange = user.RequestEmailChange(request.Email);

                if (emailChange.IsFailure)
                {
                    _logger
                        .ForContext(nameof(UpdateEnrolmentParentCommand), request, true)
                        .ForContext(nameof(EmailAddress), request.Email, true)
                        .ForContext(nameof(Error), emailChange.Error, true)
                        .Warning("Failed to update enrolment parent");

                    return Result.Failure(emailChange.Error);
                }


            }

            if (parent.PhoneNumber != request.Mobile && request.Mobile != PhoneNumber.Empty)
            {
                // Start phone number update process for account

                user.RequestPhoneChange(request.Mobile);
            }
        }
    }
}
