namespace Constellation.Core.Models.EnrolmentContext.EnrolmentUser.Events;

using DomainEvents;
using Identifiers;
using System;

public sealed record EnrolmentUserEmailConfirmedDomainEvent(
    DomainEventId Id,
    Guid UserId)
    : DomainEvent(Id);