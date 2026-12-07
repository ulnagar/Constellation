namespace Constellation.Application.Interfaces.Configuration;

public sealed class TeamsNotificationGatewayConfiguration
{
    public const string Section = "Constellation:Gateways:TeamsNotifications";

    public const int MaxPayloadBytes = 26_000;

    public bool WebhooksEnabled { get; set; }
    public Dictionary<string, string> Webhooks { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}