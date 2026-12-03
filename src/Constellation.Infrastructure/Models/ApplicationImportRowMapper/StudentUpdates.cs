namespace Constellation.Infrastructure.Models.ApplicationImportRowMapper;

using Core.Models.EnrolmentContext.EnrolmentStudent;
using Core.Models.Students.Enums;
using Core.Models.Students.ValueObjects;
using Core.ValueObjects;

internal sealed record StudentUpdates(
    Name? Name,
    StudentReferenceNumber? Srn,
    DateOnly? DateOfBirth,
    Gender? Gender,
    EmailAddress? Email)
{
    public void ApplyTo(EnrolmentStudent student)
    {
        if (Name is not null) student.UpdateStudentName(Name);
        if (Srn is not null) student.UpdateStudentReferenceNumber(Srn);
        if (DateOfBirth is not null) student.UpdateDateOfBirth(DateOfBirth.Value);
        if (Gender is not null) student.UpdateGender(Gender);
        if (Email is not null) student.UpdateStudentEmail(Email);
    }
}