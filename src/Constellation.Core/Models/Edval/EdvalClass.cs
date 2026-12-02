namespace Constellation.Core.Models.Edval;

using System;

public sealed class EdvalClass
{
    public EdvalClass(
        string classCode,
        string edvalClassCode,
        string form)
    {
        ClassCode = classCode;
        EdvalClassCode = edvalClassCode;
        Form = form;
    }

    public string ClassCode { get; private set; }
    public string EdvalClassCode { get; private set; }
    public string Form { get; private set; }

    public string OfferingName => ClassCode.Replace(" ", "", StringComparison.InvariantCultureIgnoreCase).PadLeft(7, '0');
}