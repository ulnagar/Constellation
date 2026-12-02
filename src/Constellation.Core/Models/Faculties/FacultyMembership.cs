namespace Constellation.Core.Models.Faculties;

using Constellation.Core.Models.Faculties.Identifiers;
using Constellation.Core.Primitives;
using Enums;
using StaffMembers.Identifiers;
using System;

public sealed class FacultyMembership : IAuditableEntity
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private FacultyMembership() {}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private FacultyMembership(
        StaffId staffId,
        FacultyId facultyId,
        FacultyMembershipRole role)
    {
        Id = new();
        StaffId = staffId;
        FacultyId = facultyId;
        Role = role;
    }

    public FacultyMembershipId Id { get; private set; }
    public StaffId StaffId { get; private set; }
    public FacultyId FacultyId { get; private set; }
    public FacultyMembershipRole Role { get; private set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime ModifiedAt { get; set; }
    public bool IsDeleted { get; private set; }
    public string? DeletedBy { get; set; }
    public DateTime DeletedAt { get; set; }

    internal static FacultyMembership Create(
        StaffId staffId,
        FacultyId facultyId,
        FacultyMembershipRole role)
    {
        FacultyMembership membership = new(
            staffId,
            facultyId,
            role);

        return membership;
    }

    internal void Delete() => IsDeleted = true;
}
