namespace Constellation.Core.Models;

using Enums;
using System;
using System.Collections.Generic;
using System.Linq;
public class Device
{
    public Device()
    {
        Notes = new List<DeviceNotes>();
        Allocations = new List<DeviceAllocation>();

        DateReceived = DateTime.Now;
        Status = Status.New;
    }

    public Device(string serialNumber, Status status)
    {
        Notes = new List<DeviceNotes>();
        Allocations = new List<DeviceAllocation>();

        DateReceived = DateTime.Now;

        SerialNumber = serialNumber;
        Status = status;
    }

    public string SerialNumber { get; init; } = string.Empty;
    public string Make { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Status Status { get; init; }
    public DateTime? DateWarrantyExpires { get; init; }
    public DateTime? DateReceived { get; init; }
    public DateTime? DateDisposed { get; init; }
    public ICollection<DeviceAllocation> Allocations { get; init; }
    public ICollection<DeviceNotes> Notes { get; init; }

    public bool CanAllocate()
    {
            if (IsAllocated())
                return false;

            if (Status == Status.New || Status == Status.Ready)
                return true;

            return false;
        }

    public bool IsAllocated()
    {
            if (Allocations.Any(a => !a.IsDeleted))
                return true;

            return false;
        }

    public bool CanUpdateStatus()
    {
        switch (Status)
        {
            case Status.Unknown:
            case Status.New:
            case Status.Allocated:
            case Status.Ready:
            case Status.RepairingReturning:
            case Status.RepairingChecking:
            case Status.RepairingInternal:
            case Status.RepairingVendor:
            case Status.OnHold:
                return true;
            case Status.WrittenOffWithdrawn:
            case Status.WrittenOffReplaced:
            case Status.WrittenOffDamaged:
            case Status.WrittenOffLost:
            default:
                return false;
        }
    }
}