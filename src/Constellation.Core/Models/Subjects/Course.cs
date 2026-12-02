namespace Constellation.Core.Models.Subjects;

using Constellation.Core.Models.Faculties.Identifiers;
using Enums;
using Errors;
using Identifiers;
using Offerings;
using Primitives;
using Shared;
using System.Collections.Generic;

public sealed class Course : AggregateRoot
{
    private readonly List<Offering> _offerings = [];

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private Course() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private Course(
        string name,
        string code,
        Grade grade,
        FacultyId facultyId,
        decimal fteValue,
        double targetMinutesPerCycle,
        bool requiresSciencePracLesson)
    {
        Id = new();
        Name = name;
        Code = code;
        Grade = grade;
        FacultyId = facultyId;
        FullTimeEquivalentValue = fteValue;
        TargetMinutesPerCycle = targetMinutesPerCycle;
        RequiresSciencePracLesson = requiresSciencePracLesson;
    }

    public CourseId Id { get; private set; }
    public string Name { get; private set; }
    public string Code { get; private set; }
    public Grade Grade { get; private set; }
    public FacultyId FacultyId { get; private set; }
    public decimal FullTimeEquivalentValue { get; private set; }
    public double TargetMinutesPerCycle { get; private set; }
    public bool RequiresSciencePracLesson { get; private set; }
    public IReadOnlyList<Offering> Offerings => _offerings.AsReadOnly();

    public static Result<Course> Create(
        string name,
        string code,
        Grade grade,
        FacultyId facultyId,
        decimal fteValue,
        double targetMinutesPerCycle,
        bool requiresSciencePracLesson)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result.Failure<Course>(CourseErrors.CodeEmpty);

        if (code.Length != 3)
            return Result.Failure<Course>(CourseErrors.CodeLengthInvalid);

        return new Course(
            name,
            code,
            grade,
            facultyId,
            fteValue,
            targetMinutesPerCycle,
            requiresSciencePracLesson);
    }

    public Result Update(
        string name,
        string code,
        Grade grade,
        FacultyId facultyId,
        decimal fteValue,
        double targetMinutesPerCycle,
        bool requiresSciencePracLesson)
    {
        if (string.IsNullOrWhiteSpace(code))
            return Result.Failure<Course>(CourseErrors.CodeEmpty);

        if (code.Length != 3)
            return Result.Failure<Course>(CourseErrors.CodeLengthInvalid);

        Name = name;
        Code = code;
        Grade = grade;
        FacultyId = facultyId;
        FullTimeEquivalentValue = fteValue;
        TargetMinutesPerCycle = targetMinutesPerCycle;
        RequiresSciencePracLesson = requiresSciencePracLesson;

        return Result.Success();
    }

    public override string ToString() => $"{Grade} {Name}";
}