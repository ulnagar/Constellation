namespace Constellation.Core.Models.Casuals;

using Identifiers;
using Primitives;
using System;
using ValueObjects;

public sealed class Casual : AggregateRoot, IAuditableEntity
{
    /// <summary>
    /// For EF Core Use Only
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Casual() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Casual(
        Name name,
        EmailAddress emailAddress,
        SchoolCode schoolCode)
    {
        Id = new();
        Name = name;
        EmailAddress = emailAddress;
        SchoolCode = schoolCode;
    }

    public CasualId Id { get; private set; }
    public Name Name { get; private set; }
    public EmailAddress EmailAddress { get; private set; }
    public string? EdvalTeacherId { get; private set; }
    public SchoolCode SchoolCode { get; private set; }

    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime ModifiedAt { get; set; }
    public bool IsDeleted { get; set; }
    public string? DeletedBy { get; set; }
    public DateTime DeletedAt { get; set; }

    public static Casual Create(
        Name name,
        EmailAddress email,
        SchoolCode schoolCode)
    {
        Casual casual = new Casual(name, email, schoolCode);

        // Raise domain events if necessary

        return casual;
    }

    public void Delete()
    {
        IsDeleted = true;
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedBy = null;
        DeletedAt = DateTime.MinValue;
    }

    public void Update(
        Name name,
        string edvalTeacherId,
        SchoolCode schoolCode)
    {
        Name = name;
        EdvalTeacherId = edvalTeacherId;
        SchoolCode = schoolCode;
    }
}