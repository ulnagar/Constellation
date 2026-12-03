namespace Constellation.Application.Domains.EnrolmentContext.Applications.Queries.GetApplicationsForUser;

using Core.Enums;
using Core.Models.EnrolmentContext.Application.Enums;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentStudent.Identifiers;
using Core.ValueObjects;
using System;
using ApplicationId = Core.Models.EnrolmentContext.Application.Identifiers.ApplicationId;

public sealed record StudentApplicationSummaryResponse(
    ApplicationId ApplicationId,
    EnrolmentPeriodId PeriodId,
    EnrolmentStudentId StudentId,
    Name Student,
    Grade Grade,
    string DestinationSchool,
    string PeriodName,
    ApplicationStatus Status,
    DateTimeOffset SubmittedAt);
