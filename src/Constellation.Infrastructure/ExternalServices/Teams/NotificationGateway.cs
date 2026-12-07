namespace Constellation.Infrastructure.ExternalServices.Teams;

using Application.Interfaces.Configuration;
using Application.Interfaces.Gateways.TeamsGateway;
using Core.Shared;
using Errors;
using Microsoft.Extensions.Options;
using System.Net.Mime;
using System.Text;
using System.Text.Json.Nodes;

internal sealed class NotificationGateway : ITeamsNotificationsGateway
{
    private readonly HttpClient _client;
    private readonly TeamsNotificationGatewayConfiguration _settings;
    private readonly ILogger _logger;

    public NotificationGateway(
        HttpClient client,
        IOptions<TeamsNotificationGatewayConfiguration> settings,
        ILogger logger)
    {
        _client = client;
        _settings = settings.Value;
        _logger = logger
            .ForContext<ITeamsNotificationsGateway>();
    }

    public async Task<Result> SendWebhookNotification(string channel, JsonObject payload, CancellationToken cancellationToken = default)
    {
        if (!_settings.WebhooksEnabled)
        {
            _logger
                .Information("Teams notifications disabled; skipping post to {Channel}", channel);

            return Result.Success();
        }

        if (!_settings.Webhooks.TryGetValue(channel, out var url) || string.IsNullOrWhiteSpace(url))
        {
            _logger
                .ForContext(nameof(Error), TeamsNotificationGatewayErrors.NotConfigured(channel), true)
                .Warning("No Teams webhook configured for channel {Channel}", channel);

            return Result.Failure(TeamsNotificationGatewayErrors.NotConfigured(channel));
        }

        string json = payload.ToJsonString();
        if (Encoding.UTF8.GetByteCount(json) > TeamsNotificationGatewayConfiguration.MaxPayloadBytes)
        {
            _logger
                .ForContext(nameof(Error), TeamsNotificationGatewayErrors.PayloadTooLarge, true)
                .Warning("Teams payload for {Channel} exceeds {Limit} bytes", channel, TeamsNotificationGatewayConfiguration.MaxPayloadBytes);

            return Result.Failure(TeamsNotificationGatewayErrors.PayloadTooLarge);
        }

        using var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);
        using var response = await _client.PostAsync(url, content, cancellationToken);

        // 202 Accepted only means the workflow accepted the request; rendering failures
        // appear in the workflow's run history in the Workflows app.
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            _logger
                .ForContext("Response Body", body, true)
                .ForContext(nameof(Error), TeamsNotificationGatewayErrors.WebhookRejected((int)response.StatusCode), true)
                .Warning("Teams webhook for {Channel} returned {StatusCode}", channel, (int)response.StatusCode);

            return Result.Failure(TeamsNotificationGatewayErrors.WebhookRejected((int)response.StatusCode));
        }

        return Result.Success();
    }
}
