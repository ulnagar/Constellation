namespace Constellation.Infrastructure.ExternalServices.Teams.Errors;

using Core.Shared;

public static class TeamsNotificationGatewayErrors
{
    public static Error NotConfigured(string channel) => new(
        "Teams.NotConfigured", 
        $"No Teams webhook is configured for channel '{channel}'.");

    public static readonly Error PayloadTooLarge = new(
        "Teams.PayloadTooLarge", 
        "The card payload exceeds the Teams webhook size limit.");

    public static Error WebhookRejected(int statusCode) => new(
        "Teams.WebhookRejected", 
        $"The Teams webhook returned HTTP {statusCode}.");
}
