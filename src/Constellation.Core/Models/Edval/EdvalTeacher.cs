namespace Constellation.Core.Models.Edval;

using System.Text.Json.Serialization;

public sealed class EdvalTeacher
{
    public string TeacherId { get; init; } = string.Empty;
    public string TeacherCode { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;

    [JsonPropertyName("Surname")] public string LastName { get; init; } = string.Empty;
    public string PreferredName { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Faculty { get; init; } = string.Empty;
    public string StaffType { get; init; } = string.Empty;
    public string Gender { get; init; } = string.Empty;
    public string DaysAvailable { get; init; } = string.Empty;

    [JsonPropertyName("Email")] public string EmailAddress { get; init; } = string.Empty;

    [JsonPropertyName("Phone")] public string PhoneNumber { get; init; } = string.Empty;

    [JsonPropertyName("Guid")] public string UniqueId { get; init; } = string.Empty;
}