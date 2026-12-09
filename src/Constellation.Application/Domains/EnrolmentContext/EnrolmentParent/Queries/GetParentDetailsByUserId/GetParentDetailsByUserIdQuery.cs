namespace Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Queries.GetParentDetailsByUserId;

using Abstractions.Messaging;
using System;

public sealed record GetParentDetailsByUserIdQuery(
    Guid UserId)
    : IQuery<ParentDetailsResponse>;