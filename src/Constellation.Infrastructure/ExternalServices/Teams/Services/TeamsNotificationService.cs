namespace Constellation.Infrastructure.ExternalServices.Teams.Services;

using Application.Abstractions;
using Application.Interfaces.Gateways.TeamsGateway;
using Application.Interfaces.Gateways.TeamsGateway.Notifications;
using Application.Interfaces.Services.Excel;
using Constellation.Application.Interfaces.Services;
using Core.Abstractions.Clock;
using Core.Models;
using Core.Models.SchoolContacts;
using Core.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Nodes;

internal sealed class TeamsNotificationService : ITeamsNotificationService
{
    private readonly ITeamsNotificationsGateway _gateway;
    private readonly IDateTimeProvider _dateTime;

    public TeamsNotificationService(
        ITeamsNotificationsGateway gateway,
        IDateTimeProvider dateTime)
    {
        _gateway = gateway;
        _dateTime = dateTime;
    }

    public async Task<Result> SendOfferDeclinedNotification(
        EnrolmentNotificationDetails details,
        string? courses,
        DateTimeOffset declinedAt,
        CancellationToken cancellationToken = default)
    {
        string link = $"{AppConstants.BaseUrl}/Staff/Partner/Enrolments/{details.PeriodId}/Offers/Details/{details.OfferId}";

        JsonObject offerDeclinedCard = TeamsCardBuilder.Create()
            .Header("Enrolment form declined", _dateTime.Format(declinedAt), CardTone.Attention)
            .Facts(
                ("Student", details.Student.DisplayName),
                ("Program", details.Program.Name),
                ("Courses", courses))
            .Link("View Details", link)
            .Build();

        return await _gateway.SendWebhookNotification(
            TeamsNotificationChannels.Enrolment,
            offerDeclinedCard, 
            cancellationToken);
    }

    public async Task<Result> SendChangedApplicationDataNotification(
        EnrolmentNotificationDetails details, 
        DateTimeOffset changedAt,
        IReadOnlyList<FieldChange> changes, 
        CancellationToken cancellationToken = default)
    {
        string link = $"{AppConstants.BaseUrl}/Staff/Partner/Enrolments/{details.PeriodId}/Offers/Details/{details.OfferId}";

        JsonObject changedDataCard = TeamsCardBuilder.Create()
            .Header(changes.Count == 1 ? "Parent updated a detail" : $"Parent updated {changes.Count} details",
                _dateTime.Format(changedAt),
                CardTone.Accent)
            .Facts(
                ("Student", details.Student.DisplayName),
                ("Program", details.Program.Name))
            .Changes(changes)
            .Link("View Details", link)
            .Build();

        return await _gateway.SendWebhookNotification(
            TeamsNotificationChannels.Enrolment,
            changedDataCard,
            cancellationToken);
    }

    public async Task<Result> SendLapsedOfferDigestNotification(
        DateOnly date, 
        IReadOnlyList<EnrolmentNotificationDetails> details,
        CancellationToken cancellationToken = default)
    {
        JsonObject lapsedFormsDigestCard = TeamsCardBuilder.Create()
            .Header(
                details.Count == 1 ? "1 enrolment form lapsed" : $"{details.Count} enrolment forms lapsed",
                date.ToString("D", CultureInfo.CurrentCulture),
                CardTone.Warning)
            .Table(
                ["Student", "Program"],
                details.Select(detail => (IReadOnlyList<string>)
                [
                    detail.Student.DisplayName,
                    detail.Program.Name
                ]).ToList())
            .Build();

        return await _gateway.SendWebhookNotification(
            TeamsNotificationChannels.Enrolment,
            lapsedFormsDigestCard,
            cancellationToken);
    }

    public async Task<Result> SendSchoolContactAddedNotification(
        SchoolContact contact,
        SchoolContactRole role,
        CancellationToken cancellationToken = default)
    {
        JsonObject contactAddedCard = TeamsCardBuilder.Create()
            .Header("School contact added",
                _dateTime.Format(role.CreatedAt),
                CardTone.Good)
            .Facts(
                ("Name", contact.Name.DisplayName),
                ("Email", contact.EmailAddress.Email),
                ("School", role.SchoolName),
                ("Role", role.Role.Name))
            .Build();

        return await _gateway.SendWebhookNotification(
            TeamsNotificationChannels.MasterFileChanges,
            contactAddedCard,
            cancellationToken);
    }

    public async Task<Result> SendSchoolContactDeletionRequestedNotification(
        SchoolContact contact,
        SchoolContactRole role,
        DateTimeOffset cancelledAt,
        string cancelledBy,
        string comment,
        CancellationToken cancellationToken = default)
    {
        JsonObject deletionRequestedCard = TeamsCardBuilder.Create()
            .Header("School contact removal requested",
                _dateTime.Format(cancelledAt),
                CardTone.Attention)
            .Facts(
                ("Name", contact.Name.DisplayName),
                ("Email", contact.EmailAddress.Email),
                ("School", role.SchoolName),
                ("Role", role.Role.Name),
                ("Requested By", cancelledBy),
                ("Reason", comment))
            .Build();

        return await _gateway.SendWebhookNotification(
            TeamsNotificationChannels.MasterFileChanges,
            deletionRequestedCard,
            cancellationToken);
    }
}
