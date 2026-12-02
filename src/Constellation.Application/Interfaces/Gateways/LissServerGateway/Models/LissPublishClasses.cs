namespace Constellation.Application.Interfaces.Gateways.LissServerGateway.Models;

using Core.Models.Edval;

public sealed class LissPublishClasses
{
    public string ClassCode { get; set; } = string.Empty;
    public string EdvalClassCode { get; set; } = string.Empty;
    public string Form { get; set; } = string.Empty;

    public EdvalClass ToClass()
    {
        return new(
            ClassCode,
            EdvalClassCode,
            Form
        );
    }
}