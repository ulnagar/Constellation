namespace Constellation.Core.Models.Edval;

using System;
using System.Text.Json.Serialization;

public sealed class EdvalTimetable
{
    public int DayNumber { get; set; }
    public string Period { get; set; } = string.Empty;
    public string ClassCode { get; set; } = string.Empty;
    public string TeacherId { get; set; } = string.Empty;
    public string RoomId { get; set; } = string.Empty;
    public string RoomCode { get; set; } = string.Empty;

    [JsonPropertyName("TtStructure")] public string Timetable { get; set; } = string.Empty;
    
    public string OfferingName => ClassCode.Replace(" ", "", StringComparison.InvariantCultureIgnoreCase).PadLeft(7, '0');
    public string Identifier => $"{Timetable}--{DayNumber}--{Period}--{ClassCode}--{TeacherId}";
}