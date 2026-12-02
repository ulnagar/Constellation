namespace Constellation.Core.Models.AppSettings;

using Core.Enums;
using Enums;
using StaffMembers.Identifiers;

public sealed class ContactsSettings
{
    private readonly List<StaffMemberLink> _members = [];

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private ContactsSettings() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public ContactsSettings(
        ContactPosition position)
    {
        PositionName = position;
    }

    public ContactPosition PositionName { get; private set; }
    public IReadOnlyList<StaffMemberLink> Members => _members.AsReadOnly();

    public void AddMember(StaffId staffId, ICollection<Grade> grades)
    {
        StaffMemberLink? existingEntry = _members.FirstOrDefault(entry => entry.StaffId == staffId);

        if (existingEntry is not null)
        {
            foreach (Grade grade in grades)
                existingEntry.AddGrade(grade);

            return;
        }

        StaffMemberLink newEntry = new(staffId, [.. grades]);
        _members.Add(newEntry);
    }

    public void RemoveMember(StaffId staffId, ICollection<Grade> grades)
    {
        StaffMemberLink? existingEntry = _members.FirstOrDefault(entry => entry.StaffId == staffId);

        if (existingEntry is not null)
        {
            foreach (Grade grade in grades)
                existingEntry.RemoveGrade(grade);

            if (existingEntry.Grades.Count == 0)
                _members.Remove(existingEntry);
        }
    }
}