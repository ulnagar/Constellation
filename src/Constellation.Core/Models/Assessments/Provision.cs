namespace Constellation.Core.Models.Assessments;

using Identifiers;
using ValueObjects;

public sealed class Provision
{
    /// <summary>
    /// Required for EF Core
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Provision() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public Provision(
        ProvisionCode code,
        string description)
    {
        Id = new();

        Code = code;
        Description = description;
    }

    public ProvisionId Id { get; init; }
    public ProvisionCode Code { get; private set; }
    public string Description { get; private set; }

    public void Update(
        ProvisionCode code,
        string description)
    {
        Code = code;
        Description = description;
    }
}