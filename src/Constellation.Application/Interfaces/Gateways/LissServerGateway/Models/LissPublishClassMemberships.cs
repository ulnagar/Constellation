namespace Constellation.Application.Interfaces.Gateways.LissServerGateway.Models;

using Core.Models.Edval;

public sealed class LissPublishClassMemberships
{
    public string ClassCode { get; set; } = string.Empty;
    public string EdvalClassCode { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;

    public EdvalClassMembership ToClassMembership()
    {
        return new(
            ClassCode,
            EdvalClassCode,
            StudentId
        );
    }
}