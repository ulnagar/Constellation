namespace Constellation.Core.Models.Edval;

using Enums;

public sealed class EdvalIgnore
{
    public EdvalIgnore(
        EdvalDifferenceType type,
        EdvalDifferenceSystem system,
        string identifier)
    {
        Type = type;
        System = system;
        Identifier = identifier;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private EdvalIgnore() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public EdvalDifferenceType Type { get; init; }
    public EdvalDifferenceSystem System { get; init; }
    public string Identifier { get; init; }
}