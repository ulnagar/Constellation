namespace Constellation.Core.Models.Stocktake;

using Enums;
using Identifiers;

public sealed class Difference
{
    public Difference(
        StocktakeEventId eventId,
        StocktakeSightingId sightingId,
        DifferenceCategory category) 
    {
        Id = new();
        EventId = eventId;
        SightingId = sightingId;
        Category = category;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Difference() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public DifferenceId Id { get; init; }
    public StocktakeEventId EventId { get; init; }
    public StocktakeSightingId SightingId { get; init; }
    public DifferenceCategory Category { get; init; }
    public bool Resolved { get; private set; }

    internal void SetResolved() => Resolved = true;
}
