namespace Constellation.Core.Models.Edval;

using System;
using System.Text.Json.Serialization;

public sealed class EdvalStudent
{
    [JsonPropertyName("StudentId")] public string StudentId { get; init; } = string.Empty;

    [JsonPropertyName("FirstName")] public string FirstName { get; init; } = string.Empty;

    [JsonPropertyName("Surname")] public string LastName { get; init; } = string.Empty;

    [JsonPropertyName("PreferredName")] public string PreferredName { get; init; } = string.Empty;

    [JsonPropertyName("Form")] public string Grade { get; init; } = string.Empty;

    [JsonPropertyName("RollGroup")] public string RollGroup { get; init; } = string.Empty;

    [JsonPropertyName("House")] public string House { get; init; } = string.Empty;

    [JsonPropertyName("Gender")] public string Gender { get; init; } = string.Empty;

    [JsonPropertyName("StatewideId")] public string StudentReference { get; init; } = string.Empty;

    [JsonPropertyName("Email")] public string EmailAddress { get; init; } = string.Empty;

    [JsonPropertyName("Phone")] public string PhoneNumber { get; init; } = string.Empty;

    [JsonPropertyName("Guid")] public string UniqueId { get; init; } = string.Empty;

    [JsonPropertyName("StartDate")] public DateTime StartDate { get; init; }

    [JsonPropertyName("EndDate")] public DateTime EndDate { get; init; }
}