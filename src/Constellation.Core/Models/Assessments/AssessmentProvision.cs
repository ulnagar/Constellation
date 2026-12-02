namespace Constellation.Core.Models.Assessments;

using Identifiers;
using ValueObjects;

public sealed class AssessmentProvision
{
    /// <summary>
    /// Required for EF Core
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private AssessmentProvision() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    internal AssessmentProvision(
        Provision provision)
    {
        AssessmentStudentId = new();

        ProvisionId = provision.Id;
        Code = provision.Code;
        Description = provision.Description;
    }

    public AssessmentStudentId AssessmentStudentId { get; private set; }
    public ProvisionId ProvisionId { get; private set; }

    public ProvisionCode Code { get; private set; }
    public string Description { get; private set; }
}