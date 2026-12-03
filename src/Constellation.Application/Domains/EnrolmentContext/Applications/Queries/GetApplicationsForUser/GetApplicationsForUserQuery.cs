namespace Constellation.Application.Domains.EnrolmentContext.Applications.Queries.GetApplicationsForUser;

using Abstractions.Messaging;
using Core.Models.EnrolmentContext.EnrolmentParent.Identifiers;
using System.Collections.Generic;

public sealed record GetApplicationsForUserQuery(
    Guid UserId)
    : IQuery<List<StudentApplicationSummaryResponse>>;