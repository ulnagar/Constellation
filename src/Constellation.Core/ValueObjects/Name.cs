namespace Constellation.Core.ValueObjects;

using Errors;
using Primitives;
using Shared;
using System;

public sealed class Name : ValueObject, IComparable, IEquatable<Name>
{

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Name() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Name(string firstName, string preferredName, string lastName)
    {
        FirstName = firstName;
        PreferredName = preferredName;
        LastName = lastName;
    }

    public static Result<Name> Create(string mononym)
    {
        if (string.IsNullOrEmpty(mononym))
        {
            return Result.Failure<Name>(NameErrors.FirstNameEmpty);
        }

        string[] tokens = mononym.Split(' ');
        string firstName = string.Join(' ', tokens[..^1]);
        string preferredName = firstName;
        string lastName = tokens[^1];

        return new Name(
            firstName.Trim(),
            preferredName.Trim(),
            lastName.Trim());
    }

    public static Result<Name> Create(string? firstName, string? preferredName, string? lastName)
    {
        if (string.IsNullOrEmpty(firstName))
        {
            return Result.Failure<Name>(NameErrors.FirstNameEmpty);
        }

        if (string.IsNullOrEmpty(lastName))
        {
            return Result.Failure<Name>(NameErrors.LastNameEmpty);
        }

        if (string.IsNullOrEmpty(preferredName))
        {
            preferredName = firstName;
        }

        return new Name(
            firstName.Trim(),
            preferredName.Trim(),
            lastName.Trim());
    }

    public string FirstName { get; }
    public string PreferredName { get; }
    public string LastName { get; }
    public string DisplayName => string.IsNullOrWhiteSpace(PreferredName) ? $"{FirstName} {LastName}" : $"{PreferredName} {LastName}";
    public string SortOrder => string.IsNullOrWhiteSpace(PreferredName) ? $"{LastName}, {FirstName}" : $"{LastName}, {PreferredName}";

    public override string ToString() => DisplayName;

    public int CompareTo(object? obj)
    {
        if (obj is Name other)
        {
            return string.Compare(SortOrder, other.SortOrder, StringComparison.Ordinal);
        }

        return -1;
    }

    public static implicit operator string(Name? name) =>
        name is null ? string.Empty : name.ToString();

    public bool Equals(Name? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return base.Equals(other) && 
               FirstName == other.FirstName && 
               PreferredName == other.PreferredName && 
               LastName == other.LastName;
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return FirstName;
        yield return PreferredName;
        yield return LastName;
    }

    public override bool Equals(object? obj) => 
        ReferenceEquals(this, obj) || obj is Name other && Equals(other);

    public override int GetHashCode() => 
        HashCode.Combine(base.GetHashCode(), FirstName, PreferredName, LastName);

    public static bool operator ==(Name? left, Name? right) =>
        Equals(left, right);

    public static bool operator !=(Name? left, Name? right) =>
        !Equals(left, right);

    public static bool operator <(Name? left, Name? right) =>
        left is null ? right is not null : left.CompareTo(right) < 0;

    public static bool operator >(Name? left, Name? right) =>
        left is not null && left.CompareTo(right) > 0;

    public static bool operator <=(Name? left, Name? right) =>
        left is null || left.CompareTo(right) <= 0;

    public static bool operator >=(Name? left, Name? right) =>
        left is null || left.CompareTo(right) >= 0;
}
