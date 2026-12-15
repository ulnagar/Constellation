namespace Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Queries.GetParentDetailsByUserId;

using Abstractions.Messaging;
using Core.Models.EnrolmentContext.EnrolmentParent;
using Core.Models.EnrolmentContext.EnrolmentParent.Errors;
using Core.Models.EnrolmentContext.EnrolmentParent.Repositories;
using Core.Models.EnrolmentContext.EnrolmentStudent;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Core.Models.EnrolmentContext.EnrolmentUser.Errors;
using Core.Shared;
using Core.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Serilog;

internal sealed class GetParentDetailsByUserIdQueryHandler
: IQueryHandler<GetParentDetailsByUserIdQuery, ParentDetailsResponse>
{
    private readonly UserManager<EnrolmentUser> _userManager;
    private readonly IEnrolmentParentRepository _parentRepository;
    private readonly ILogger _logger;

    public GetParentDetailsByUserIdQueryHandler(
        UserManager<EnrolmentUser> userManager,
        IEnrolmentParentRepository parentRepository,
        ILogger logger)
    {
        _userManager = userManager;
        _parentRepository = parentRepository;
        _logger = logger
            .ForContext<GetParentDetailsByUserIdQuery>();
    }

    public async Task<Result<ParentDetailsResponse>> Handle(GetParentDetailsByUserIdQuery request, CancellationToken cancellationToken)
    {
        EnrolmentUser? user = await _userManager.FindByIdAsync(request.UserId.ToString());

        if (user is null)
        {
            _logger
                .ForContext(nameof(GetParentDetailsByUserIdQuery), request, true)
                .ForContext(nameof(Error), EnrolmentUserErrors.NotFound(request.UserId), true)
                .Warning("Could not retrieve parent details from database");

            return Result.Failure<ParentDetailsResponse>(EnrolmentUserErrors.NotFound(request.UserId));
        }

        List<EnrolmentParent> parents = await _parentRepository.GetByUserId(request.UserId, cancellationToken);

        if (parents.Count == 0)
        {
            _logger
                .ForContext(nameof(GetParentDetailsByUserIdQuery), request, true)
                .ForContext(nameof(Error), EnrolmentParentErrors.NoneFound, true)
                .Warning("Could not retrieve parent details from database");

            return Result.Failure<ParentDetailsResponse>(EnrolmentParentErrors.NoneFound);
        }

        if (parents.Count > 1)
        {
            _logger
                .ForContext(nameof(GetParentDetailsByUserIdQuery), request, true)
                .ForContext(nameof(Error), EnrolmentParentErrors.TooMany, true)
                .Warning("Could not retrieve parent details from database");

            return Result.Failure<ParentDetailsResponse>(EnrolmentParentErrors.TooMany);
        }

        EnrolmentParent parent = parents.First();

        List<ParentDetailsResponse.Student> students = [];

        foreach (EnrolmentStudent student in parent.Students)
        {
            students.Add(new ParentDetailsResponse.Student(
                student.Id,
                student.Name,
                student.Gender,
                student.DateOfBirth));
        }

        List<ParentDetailsResponse.Passkey> passkeys = [];

        foreach (EnrolmentUserPasskey passkey in user.PasskeyCredentials)
        {
            passkeys.Add(new(
                passkey.Name,
                passkey.AaGuid,
                passkey.CreatedAt,
                passkey.CredentialId));
        }

        ParentDetailsResponse response = new(
            parent.Id,
            user.Id,
            parent.Name,
            parent.Email,
            parent.PhoneNumber,
            user.PendingPhone != PhoneNumber.Empty,
            user.PendingPhone,
            parent.MailingAddress,
            students,
            passkeys);

        return response;
    }
}
