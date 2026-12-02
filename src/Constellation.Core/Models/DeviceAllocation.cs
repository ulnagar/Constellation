namespace Constellation.Core.Models;

using Constellation.Core.Models.Students.Identifiers;
using Students;
using System;

public class DeviceAllocation
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private DeviceAllocation()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    { }

    public int Id { get; init; }
    public Student Student { get; init; }
    public StudentId StudentId { get; init; }
    public Device Device { get; init; }
    public string SerialNumber { get; init; }
    public DateTime DateAllocated { get; init; }
    public bool IsDeleted { get; init; }
    public DateTime? DateDeleted { get; init; }
}