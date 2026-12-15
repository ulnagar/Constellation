namespace Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Queries.GetParentDetailsByUserId;

using Core.Models.EnrolmentContext.EnrolmentParent.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentStudent.Identifiers;
using Core.Models.Students.Enums;
using Core.ValueObjects;
using System;

public sealed record ParentDetailsResponse(
    EnrolmentParentId ParentId,
    Guid? UserId,
    Name Name,
    EmailAddress Email,
    PhoneNumber PhoneNumber,
    bool PendingPhoneChange,
    PhoneNumber PendingPhone,
    MailingAddress? MailingAddress,
    IReadOnlyList<ParentDetailsResponse.Student> Students,
    IReadOnlyList<ParentDetailsResponse.Passkey> Passkeys)
{
    public sealed record Student(
        EnrolmentStudentId StudentId,
        Name Name,
        Gender Gender,
        DateOnly? DateOfBirth);

    public sealed record Passkey(
        string Name,
        Guid aaGuid,
        DateTimeOffset CreatedAt,
        byte[] CredentialId);
}
