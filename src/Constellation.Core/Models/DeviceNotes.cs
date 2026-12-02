namespace Constellation.Core.Models;

using System;

public class DeviceNotes
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private DeviceNotes() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public int Id { get; init; }
    public string SerialNumber { get; init; }
    public Device Device { get; init; }
    public DateTime DateEntered { get; init; }
    public string Details { get; init; }
}