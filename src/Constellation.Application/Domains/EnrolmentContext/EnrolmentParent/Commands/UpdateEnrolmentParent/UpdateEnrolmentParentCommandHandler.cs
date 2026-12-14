namespace Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Commands.UpdateEnrolmentParent;

using Abstractions.Messaging;
using Core.Models.EnrolmentContext.EnrolmentParent.Errors;
using Core.Models.EnrolmentContext.EnrolmentParent.Repositories;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Core.Shared;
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
                .Warning("Failed to update enrolment parent. Parent not found.");

            return Result.Failure(EnrolmentParentErrors.NotFound(request.ParentId));
        }

        if (parent.Email != request.Email)
        {

        }
    }
}
