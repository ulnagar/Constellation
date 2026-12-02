namespace Constellation.Core.Models.Students.Repositories;

using Constellation.Core.Enums;
using Constellation.Core.ValueObjects;
using Identifiers;
using Models.Identifiers;
using Offerings.Identifiers;
using Subjects.Identifiers;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ValueObjects;

public interface IStudentRepository
{
    Task<List<Student>> GetFuzzyNameSearch(string name, CancellationToken cancellationToken = default);
    Task<List<Student>> GetAll(CancellationToken cancellationToken = default);
    Task<Student?> GetById(StudentId studentId, CancellationToken cancellationToken = default);
    Task<Student?> GetBySRN(StudentReferenceNumber studentReferenceNumber, CancellationToken cancellationToken = default);
    Task<List<Student>> GetCurrentStudents(CancellationToken cancellationToken = default);
    Task<List<Student>> GetInactiveStudents(CancellationToken cancellationToken = default);
    Task<List<Student>> GetListFromIds(ICollection<StudentId> studentIds, CancellationToken cancellationToken = default);
    Task<List<Student>> GetCurrentEnrolmentsForOffering(OfferingId offeringId, CancellationToken cancellationToken = default);
    Task<List<Student>> GetCurrentEnrolmentsForCourse(CourseId courseId, CancellationToken cancellationToken = default);
    Task<List<Student>> GetEnrolmentsForCourseThisYear(CourseId courseId, CancellationToken cancellationToken = default);
    Task<bool> IsValidStudentId(StudentId studentId, CancellationToken cancellationToken = default);
    Task<List<Student>> GetFilteredStudents(ICollection<OfferingId> offeringIds, ICollection<CourseId> courseIds, ICollection<Grade> grades, ICollection<SchoolCode> schoolCodes, CancellationToken cancellationToken = default);
    Task<List<Student>> GetCurrentStudentsFromSchool(SchoolCode schoolCode, CancellationToken cancellationToken = default);
    Task<List<Student>> GetCurrentStudentFromGrade(Grade grade, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a current student with a specified email address. Only returns current students.
    /// </summary>
    /// <param name="emailAddress"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Student?> GetCurrentByEmailAddress(EmailAddress emailAddress, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get any student with a specified email address. Can return deleted students.
    /// </summary>
    /// <param name="emailAddress"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Student?> GetAnyByEmailAddress(EmailAddress emailAddress, CancellationToken cancellationToken = default);

    Task<int> GetCountCurrentStudentsWithPartialAbsenceScanDisabled(CancellationToken cancellationToken = default);
    Task<int> GetCountCurrentStudentsWithWholeAbsenceScanDisabled(CancellationToken cancellationToken = default);
    Task<int> GetCountCurrentStudentsWithoutSentralId(CancellationToken cancellationToken = default);
    Task<List<Student>> GetCurrentStudentsWithoutSentralId(CancellationToken cancellationToken = default);
    Task<int> GetCountCurrentStudentsWithAwardOverages(CancellationToken cancellationToken = default);
    Task<int> GetCountCurrentStudentsWithPendingAwards(CancellationToken cancellationToken = default);
    Task<int> GetCountCurrentStudentsFromSchool(SchoolCode schoolCode, CancellationToken cancellationToken = default);
    Task<StudentId> GetStudentIdFromNameFragments(string[] names, CancellationToken cancellationToken = default);
    Task<Dictionary<string, List<Student>>> GetCurrentEnrolmentsForCourseWithOfferingName(CourseId courseId, CancellationToken cancellationToken = default);
    Task<List<Student>> GetEnrolledForDates(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task<List<Student>> ForInterviewsExportAsync(ICollection<Grade> filterGrades, ICollection<OfferingId> filterClasses, CancellationToken cancellationToken = default);

    void Insert(Student student);
}
