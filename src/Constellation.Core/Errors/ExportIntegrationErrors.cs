namespace Constellation.Core.Errors;

using Constellation.Core.Shared;

public static class ExportIntegrationErrors
{
    public static readonly Error NoItemsToInclude = new(
        "Export.NoItemsToInclude",
        "Could not find any items to include in report");
}