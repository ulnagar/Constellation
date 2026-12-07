namespace Constellation.Application.Interfaces.Gateways.TeamsGateway.Notifications;

/// <summary>A single field's before/after values.</summary>
public readonly record struct FieldChange(string Label, string? Before, string? After);