namespace Constellation.Application.Interfaces.Services;

using Core.Shared;
using Gateways.TeamsGateway.Notifications;
using System;
using System.Collections.Generic;

public interface ITeamsNotificationService
{
    Task<Result> SendOfferDeclinedNotification(EnrolmentNotificationDetails details, string? courses, DateTimeOffset declinedAt, CancellationToken cancellationToken = default);

    Task<Result> SendChangedApplicationDataNotification(EnrolmentNotificationDetails details, DateTimeOffset changedAt, IReadOnlyList<FieldChange> changes, CancellationToken cancellationToken = default);

    Task<Result> SendLapsedOfferDigestNotification(DateOnly date, IReadOnlyList<EnrolmentNotificationDetails> details, CancellationToken cancellationToken = default);
}
