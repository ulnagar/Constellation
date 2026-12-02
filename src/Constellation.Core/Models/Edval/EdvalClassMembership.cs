namespace Constellation.Core.Models.Edval;

using System;

public sealed class EdvalClassMembership
{
    public EdvalClassMembership(
        string classCode,
        string edvalClassCode,
        string studentId)
    {
        ClassCode = classCode;
        EdvalClassCode = edvalClassCode;
        StudentId = studentId;
    }

    public string ClassCode { get; private set; }
    public string EdvalClassCode { get; private set; }
    public string StudentId { get; private set; }

    public string OfferingName => ClassCode.Replace(" ", "", StringComparison.InvariantCultureIgnoreCase).PadLeft(7, '0');

    public string Identifier => $"{EdvalClassCode}--{StudentId}";
}