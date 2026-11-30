namespace Constellation.Application.Domains.Import.Helpers;

using Constellation.Application.Models.ImportCache;
using System.Collections.Generic;

public static class ImportRowValueAccessor
{
    public static bool IsMapped(IReadOnlyDictionary<string, string?> columnMapping, string fieldKey) =>
        columnMapping.TryGetValue(fieldKey, out string? header) && !string.IsNullOrWhiteSpace(header);

    public static string? Get(
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        string fieldKey)
    {
        if (!columnMapping.TryGetValue(fieldKey, out string? header) || string.IsNullOrWhiteSpace(header))
            return null;

        return Normalize(row.Values.GetValueOrDefault(header));
    }

    private static string? Normalize(string? value)
    {
        if (value is null)
            return null;

        string trimmed = value.Trim();

        // A cell that's whitespace-only (e.g. " ") should behave the same as a
        // genuinely blank cell downstream — not as a non-empty string of spaces.
        return trimmed.Length == 0 ? null : trimmed;
    }
}
