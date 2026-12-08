namespace Constellation.Application.Interfaces.Services;

using Constellation.Core.Models.SchoolContacts;
using Core.Shared;
using Gateways.TeamsGateway.Notifications;
using System;
using System.Collections.Generic;

public interface ITeamsNotificationService
{
    Task<Result> SendOfferDeclinedNotification(EnrolmentNotificationDetails details, string? courses, DateTimeOffset declinedAt, CancellationToken cancellationToken = default);

    Task<Result> SendChangedApplicationDataNotification(EnrolmentNotificationDetails details, DateTimeOffset changedAt, IReadOnlyList<FieldChange> changes, CancellationToken cancellationToken = default);

    Task<Result> SendLapsedOfferDigestNotification(DateOnly date, IReadOnlyList<EnrolmentNotificationDetails> details, CancellationToken cancellationToken = default);

    Task<Result> SendSchoolContactAddedNotification(SchoolContact contact, SchoolContactRole role, CancellationToken cancellationToken = default);

    Task<Result> SendSchoolContactDeletionRequestedNotification(SchoolContact contact, SchoolContactRole role, DateTimeOffset cancelledAt, string cancelledBy, string comment, CancellationToken cancellationToken = default);
}
