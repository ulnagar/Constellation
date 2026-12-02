namespace Constellation.Core.Models.AppSettings;

using Enums;

public sealed class SentralSettings
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private SentralSettings() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public SentralSettings(
        SentralPath type,
        string path)
    {
        Type = type;
        Path = path;
    }

    public SentralPath Type { get; private set; }
    public string Path { get; private set; } = string.Empty;
}