namespace Constellation.Core.Models.Edval;

using Enums;
using Identifiers;

public sealed class Difference
{
    public Difference(
        EdvalDifferenceType type,
        EdvalDifferenceSystem system,
        string identifier,
        string description,
        bool ignored = false)
    {
        Id = new();
        Type = type;
        System = system;
        Identifier = identifier;
        Description = description;
        Ignored = ignored;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Difference() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public DifferenceId Id { get; init; }
    public EdvalDifferenceType Type { get; init; }
    public EdvalDifferenceSystem System { get; init; }
    public string Identifier { get; init; }
    public string Description { get; init; }
    public bool Ignored { get; private set; }

    public void SetIgnored(bool value) => Ignored = value;
    public EdvalIgnore CreateIgnoreRecord() => new(Type, System, Identifier);
}