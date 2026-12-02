namespace Constellation.Core.Models.Assessments;

using Auth;
using Core.ValueObjects;
using Identifiers;
using Shared;

public sealed class AssessmentSubmission
{
    /// <summary>
    /// Required for EF Core
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private AssessmentSubmission() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public AssessmentSubmission(
        AssessmentStudentId assessmentStudentId,
        AppUser user)
    {
        Id = new();

        AssessmentStudentId = assessmentStudentId;
        SubmittedAt = DateTimeOffset.UtcNow;
        SubmittedBy = user.Name;

        Result<EmailAddress> email = EmailAddress.Create(user.Email);

        if (email.IsSuccess)
            SubmittedByEmail = email.Value;
        else
            SubmittedByEmail = EmailAddress.None;
    }

    public SubmissionId Id { get; init; }
    public AssessmentStudentId AssessmentStudentId { get; private set; }

    public DateTimeOffset SubmittedAt { get; private set; }
    public string SubmittedBy { get; private set; }
    public EmailAddress SubmittedByEmail { get; private set; }

    public DateTimeOffset? ForwardedAt { get; private set; }

    public void MarkForwarded() =>
        ForwardedAt = DateTimeOffset.UtcNow;
}