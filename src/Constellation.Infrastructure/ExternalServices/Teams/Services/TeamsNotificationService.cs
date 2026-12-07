namespace Constellation.Infrastructure.ExternalServices.Teams.Services;

using Application.Abstractions;
using Application.Interfaces.Gateways.TeamsGateway;
using Application.Interfaces.Gateways.TeamsGateway.Notifications;
using Application.Interfaces.Services.Excel;
using Constellation.Application.Interfaces.Services;
using Core.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Nodes;

internal sealed class TeamsNotificationService : ITeamsNotificationService
{
    private readonly ITeamsNotificationsGateway _gateway;

    public TeamsNotificationService(
        ITeamsNotificationsGateway gateway)
    {
        _gateway = gateway;
    }

    public async Task<Result> SendOfferDeclinedNotification(
        EnrolmentNotificationDetails details,
        string? courses,
        DateTimeOffset declinedAt,
        CancellationToken cancellationToken = default)
    {
        string link = $"{AppConstants.BaseUrl}/Staff/Partner/Enrolments/{details.PeriodId}/Offers/Details/{details.OfferId}";

        JsonObject offerDeclinedCard = TeamsCardBuilder.Create()
            .Header("Enrolment form declined", Format(declinedAt), CardTone.Attention)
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
                Format(changedAt),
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

    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

    private static string Format(DateTimeOffset value) =>
        TimeZoneInfo.ConvertTime(value, Zone)
            .ToString("d MMM yyyy, h:mm tt", CultureInfo.GetCultureInfo("en-AU"));
}
