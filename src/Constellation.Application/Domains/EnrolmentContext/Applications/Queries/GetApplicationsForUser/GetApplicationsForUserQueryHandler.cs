namespace Constellation.Application.Domains.EnrolmentContext.Applications.Queries.GetApplicationsForUser;

using Abstractions.Messaging;
using Core.Models.EnrolmentContext.Application;
using Core.Models.EnrolmentContext.Application.Errors;
using Core.Models.EnrolmentContext.Application.Repositories;
using Core.Models.EnrolmentContext.EnrolmentParent;
using Core.Models.EnrolmentContext.EnrolmentParent.Errors;
using Core.Models.EnrolmentContext.EnrolmentParent.Repositories;
using Core.Models.EnrolmentContext.EnrolmentPeriod;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Errors;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Repositories;
using Core.Models.EnrolmentContext.EnrolmentStudent;
using Core.Models.EnrolmentContext.EnrolmentStudent.Errors;
using Core.Models.EnrolmentContext.EnrolmentStudent.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentStudent.Repositories;
using Core.Shared;
using Serilog;
using System.Collections.Generic;

internal sealed class GetApplicationsForUserQueryHandler
: IQueryHandler<GetApplicationsForUserQuery, List<StudentApplicationSummaryResponse>>
{
    private readonly IEnrolmentParentRepository _parentRepository;
    private readonly IEnrolmentPeriodRepository _periodRepository;
    private readonly IEnrolmentApplicationRepository _applicationRepository;
    private readonly IEnrolmentStudentRepository _studentRepository;
    private readonly ILogger _logger;

    public GetApplicationsForUserQueryHandler(
        IEnrolmentParentRepository parentRepository,
        IEnrolmentPeriodRepository periodRepository,
        IEnrolmentApplicationRepository applicationRepository,
        IEnrolmentStudentRepository studentRepository,
        ILogger logger)
    {
        _parentRepository = parentRepository;
        _periodRepository = periodRepository;
        _applicationRepository = applicationRepository;
        _studentRepository = studentRepository;
        _logger = logger
            .ForContext<GetApplicationsForUserQuery>();
    }

    public async Task<Result<List<StudentApplicationSummaryResponse>>> Handle(GetApplicationsForUserQuery request, CancellationToken cancellationToken)
    {
        List<EnrolmentParent> parents = await _parentRepository.GetByUserId(request.UserId, cancellationToken);

        if (parents.Count != 1)
        {
            _logger
                .ForContext(nameof(GetApplicationsForUserQuery), request, true)
                .ForContext(nameof(Error), EnrolmentParentErrors.InvalidId, true)
                .Warning("Failed to retrieve enrolment applications for Parent");

            return Result.Failure<List<StudentApplicationSummaryResponse>>(EnrolmentPeriodErrors.InvalidId);
        }

        EnrolmentParent parent = parents.First();

        List<Application> applications = await _applicationRepository.GetApplicationsByParent(parent.Id, cancellationToken);

        if (applications.Count == 0)
        {
            _logger
                .ForContext(nameof(GetApplicationsForUserQuery), request, true)
                .ForContext(nameof(Error), EnrolmentApplicationErrors.NotFoundByParent(parent.Id), true)
                .Warning("Failed to retrieve enrolment applications for Parent");

            return Result.Failure<List<StudentApplicationSummaryResponse>>(EnrolmentApplicationErrors.NotFoundByParent(parent.Id));
        }

        List<EnrolmentPeriodId> periodIds = applications.Select(entry => entry.PeriodId).Distinct().ToList();

        List<EnrolmentPeriod> periods = await _periodRepository.GetListFromIds(periodIds, cancellationToken);

        if (periods.Count == 0)
        {
            _logger
                .ForContext(nameof(GetApplicationsForUserQuery), request, true)
                .ForContext(nameof(Error), EnrolmentPeriodErrors.NoneFound, true)
                .Warning("Failed to retrieve enrolment applications for Parent");

            return Result.Failure<List<StudentApplicationSummaryResponse>>(EnrolmentPeriodErrors.NoneFound);
        }

        List<EnrolmentStudentId> studentIds = applications.Select(entry => entry.StudentId).Distinct().ToList();

        List<EnrolmentStudent> students = await _studentRepository.GetListFromIds(studentIds, cancellationToken);

        if (students.Count == 0)
        {
            _logger
                .ForContext(nameof(GetApplicationsForUserQuery), request, true)
                .ForContext(nameof(Error), EnrolmentStudentErrors.NoneFound, true)
                .Warning("Failed to retrieve enrolment applications for Parent");

            return Result.Failure<List<StudentApplicationSummaryResponse>>(EnrolmentStudentErrors.NoneFound);
        }

        List<StudentApplicationSummaryResponse> responses = [];

        foreach (Application application in applications)
        {
            EnrolmentStudent? student = students.FirstOrDefault(entry => entry.Id == application.StudentId);

            if (student is null)
                continue;

            EnrolmentPeriod? period = periods.FirstOrDefault(entry => entry.Id == application.PeriodId);

            if (period is null)
                continue;

            StudentApplicationSummaryResponse response = new(
                application.Id,
                period.Id,
                student.Id,
                student.Name,
                application.Grade,
                application.DestinationSchool ?? string.Empty,
                $"{period.Year} {period.Program}",
                application.Status,
                DateTimeOffset.Now);

            responses.Add(response);
        }

        return responses;
    }
}
