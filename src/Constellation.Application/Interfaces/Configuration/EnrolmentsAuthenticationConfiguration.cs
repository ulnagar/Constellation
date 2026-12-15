namespace Constellation.Application.Interfaces.Configuration;

using System.Security.Cryptography;

public sealed class EnrolmentsAuthenticationConfiguration
{
    public const string Section = "Authentication:Enrolments";

    public string Secret { get; set; } = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    public TimeSpan Window { get; set; } = TimeSpan.FromMinutes(5);
}