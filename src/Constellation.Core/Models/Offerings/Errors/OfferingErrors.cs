namespace Constellation.Core.Models.Offerings.Errors;

using Constellation.Core.Models.Students.Identifiers;
using Constellation.Core.Models.Subjects.Identifiers;
using Identifiers;
using Shared;
using System;

public static class OfferingErrors
{
    public static readonly Func<int, string, Error> SearchFailed = (year, course) => new(
        "Offerings.Offering.SearchFailed",
        $"Could not identify Offering from Year {year} and name {course}.");

    public static readonly Func<OfferingId, Error> NotFound = id => new(
        "Offerings.Offering.NotFound",
        $"Could not find Offering with Id {id}");

    public static readonly Func<CourseId, Error> NotFoundInCourse = id => new(
        "Offerings.Offering.NotFoundInCourse",
        $"Could not find any Offering linked with Course with Id {id}");

    public static readonly Func<StudentId, Error> NotFoundForStudent = id => new(
        "Offerings.Offering.NotFoundForStudent",
        $"Could not find any Offering linked with Student with Id {id}");

    public static readonly Func<StudentId, Error> TooManyForStudent = id => new(
        "Offerings.Offering.TooManyForStudent",
        $"Found too many Offerings linked with Student with Id {id}");

    public static readonly Func<string, Error> NotFoundForTeacher = id => new(
        "Offerings.Offering.NotFoundForTeacher",
        $"Could not find any Offering linked with Teacher with Id {id}");

    public static readonly Func<string, Error> NotFoundForResource = id => new(
        "Offerings.Offering.NotFoundForResource",
        $"Could not find any Offering linked with Resource with Id {id}");

    public static readonly Func<string, Error> NotFoundForName = name => new(
        "Offerings.Offering.NotFoundForName",
        $"Could not find any Offering with Name {name}");

    public static readonly Error IsNull = new(
        "Offerings.Offering.IsNull",
        "An Offering is required, but none supplied");

    public static readonly Error NoneFound = new(
        "Offerings.Offering.NoneFound",
        "No Offerings were found");
    
    public static readonly Error AddTeacherAlreadyExists = new(
        "Offerings.Offering.AddTeacher.AlreadyExists",
        "A Teacher Assignment with those details already exists");

    public static readonly Error RemoveTeacherNotFound = new(
        "Offerings.Offering.RemoveTeacher.NotFound",
        "A Teacher Assignment with those details could not be found");

    public static readonly Error AddSessionAlreadyExists = new(
        "Offerings.Offering.AddSession.AlreadyExists",
        "A Session with those details already exists");

    public static readonly Error RemoveSessionNotFound = new(
        "Offerings.Offering.RemoveSession.NotFound",
        "A Session with those details could not be found");
}
