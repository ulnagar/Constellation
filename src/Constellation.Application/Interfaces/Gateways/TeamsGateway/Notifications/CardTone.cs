namespace Constellation.Application.Interfaces.Gateways.TeamsGateway.Notifications;

/// <summary>Colour treatment for a card's header band.</summary>
public enum CardTone
{
    Default,
    /// <summary>Green. Positive outcomes.</summary>
    Good,
    /// <summary>Amber. Needs a look.</summary>
    Warning,
    /// <summary>Red. Negative outcomes.</summary>
    Attention,
    /// <summary>Grey highlight.</summary>
    Emphasis,
    /// <summary>Theme accent colour.</summary>
    Accent
}