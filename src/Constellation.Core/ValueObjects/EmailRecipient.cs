namespace Constellation.Core.ValueObjects;

using Errors;
using Primitives;
using Shared;
using System.Collections.Generic;
using System.Reflection;

public sealed class EmailRecipient : ValueObject<EmailRecipient, string>, IValueObject<EmailRecipient, string>
{
    private static readonly Dictionary<string, EmailRecipient> _enumerations = CreateEnumerations();

    public static readonly EmailRecipient AuroraCollege = new("Aurora College", "auroracoll-h.school@det.nsw.edu.au");
    public static readonly EmailRecipient AbsencesMailbox = new("Aurora College - Absences", "AuroraCollege.Absences@det.nsw.edu.au");
    public static readonly EmailRecipient SupportQueue = new("Aurora College", "support@aurora.nsw.edu.au");
    public static readonly EmailRecipient InfoTechTeam = new("Aurora College IT Support", "auroracollegeitsupport@det.nsw.edu.au");
    public static readonly EmailRecipient NoReply = new("Aurora College", "noreply@aurora.nsw.edu.au");

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private EmailRecipient() {} // Required by EF Core
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private EmailRecipient(string name, string email)
    {
        Name = name;
        Value = email;
    }

    public static Result<EmailRecipient> Create(string name, string email)
    {
        Result<EmailAddress> address = EmailAddress.Create(email);

        if (address.IsFailure)
            return Result.Failure<EmailRecipient>(address.Error);

        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<EmailRecipient>(EmailRecipientErrors.NameEmpty);

        return new EmailRecipient(name, email);
    }

    public static Result<EmailRecipient> Create(Name name, EmailAddress email) =>
        new EmailRecipient(name.DisplayName, email.Email);

    public string Name { get; private set; }
    public string Email => Value;

    /// <summary>
    /// Returns NoReply if the email address is not found in the enumerations.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public static EmailRecipient FromValue(string value) =>
        _enumerations.GetValueOrDefault(value, NoReply);

    private static Dictionary<string, EmailRecipient> CreateEnumerations()
    {
        Type enumerationType = typeof(EmailRecipient);

        IEnumerable<EmailRecipient> fieldsForType = enumerationType
            .GetProperties(
                BindingFlags.Public |
                BindingFlags.Static |
                BindingFlags.FlattenHierarchy)
            .Where(fieldInfo =>
                enumerationType.IsAssignableFrom(fieldInfo.PropertyType))
            .Select(fieldInfo =>
                (EmailRecipient)fieldInfo.GetValue(default)!);

        return fieldsForType.ToDictionary(x => x.Email);
    }
}