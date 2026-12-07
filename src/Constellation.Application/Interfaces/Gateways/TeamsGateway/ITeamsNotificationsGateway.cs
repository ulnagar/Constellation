namespace Constellation.Application.Interfaces.Gateways.TeamsGateway;

using Core.Shared;
using System.Text.Json.Nodes;

public interface ITeamsNotificationsGateway
{
    Task<Result> SendWebhookNotification(string channel, JsonObject payload, CancellationToken cancellationToken = default);
}