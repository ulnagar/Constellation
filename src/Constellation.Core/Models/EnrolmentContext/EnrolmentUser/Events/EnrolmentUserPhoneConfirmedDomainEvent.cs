namespace Constellation.Core.Models.EnrolmentContext.EnrolmentUser.Events;

using DomainEvents;
using Identifiers;

public sealed record EnrolmentUserPhoneConfirmedDomainEvent(
    DomainEventId Id,
    Guid UserId)
    : DomainEvent(Id);