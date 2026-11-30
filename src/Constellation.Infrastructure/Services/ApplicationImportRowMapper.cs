namespace Constellation.Infrastructure.Services;

using Application.Common.Errors;
using Application.Domains.EnrolmentContext.Applications.Models;
using Application.Domains.Import.Helpers;
using Application.Domains.Import.Interfaces;
using Application.Domains.Import.Models;
using Application.Interfaces.Repositories;
using Application.Models.ImportCache;
using Core.Enums;
using Core.Errors;
using Core.Models;
using Core.Models.EnrolmentContext.Application;
using Core.Models.EnrolmentContext.Application.Enums;
using Core.Models.EnrolmentContext.EnrolmentParent;
using Core.Models.EnrolmentContext.EnrolmentParent.Errors;
using Core.Models.EnrolmentContext.EnrolmentParent.Repositories;
using Core.Models.EnrolmentContext.EnrolmentStudent;
using Core.Models.Identifiers;
using Core.Models.Students.Enums;
using Core.Models.Students.Errors;
using Core.Models.Students.ValueObjects;
using Core.Shared;
using Core.ValueObjects;
using System.Collections.Generic;
using System.Globalization;

internal sealed class ApplicationImportRowMapper : IImportRowMapper<(Application Application, EnrolmentStudent Student), ApplicationImportContext>
{
    // Parent dedup lookup
    private readonly Dictionary<string, EnrolmentParent> _parentsByEmail = new(StringComparer.OrdinalIgnoreCase);

    private readonly ISchoolRepository _schoolRepository;

    public ApplicationImportRowMapper(
        ISchoolRepository schoolRepository)
    {
        _schoolRepository = schoolRepository;
    }

    public async Task<Result<(Application Application, EnrolmentStudent Student)>> MapNew(
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        ApplicationImportContext context,
        CancellationToken cancellationToken = default)
    {
        string? Get(string fieldKey) => ImportRowValueAccessor.Get(row, columnMapping, fieldKey);

        string? studentReferenceNumber = Get(EnrolmentApplicationImportFields.StudentReferenceNumber);
        string? studentNameFirst = Get(EnrolmentApplicationImportFields.StudentNameFirst);
        string? studentNamePreferred = Get(EnrolmentApplicationImportFields.StudentNamePreferred);
        string? studentNameLast = Get(EnrolmentApplicationImportFields.StudentNameLast);
        string? dateOfBirth = Get(EnrolmentApplicationImportFields.DateOfBirth);
        string? genderString = Get(EnrolmentApplicationImportFields.Gender);
        string? studentEmailAddress = Get(EnrolmentApplicationImportFields.StudentEmailAddress);
        string? parentEmailAddress = Get(EnrolmentApplicationImportFields.ParentEmailAddress);
        string? applicationReference = Get(EnrolmentApplicationImportFields.ApplicationReference);
        string? currentSchoolName = Get(EnrolmentApplicationImportFields.CurrentSchoolName);
        string? destinationSchoolName = Get(EnrolmentApplicationImportFields.DestinationSchoolName);
        string? grade = Get(EnrolmentApplicationImportFields.Grade);
        string? courseList = Get(EnrolmentApplicationImportFields.Subjects);

        if (string.IsNullOrWhiteSpace(studentNameFirst))
            return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.RequiredFieldMissing("Student First Name", row.RowNumber));

        if (string.IsNullOrWhiteSpace(studentNameLast))
            return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.RequiredFieldMissing("Student Last Name", row.RowNumber));

        if (string.IsNullOrWhiteSpace(grade))
            return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.RequiredFieldMissing("Grade", row.RowNumber));

        Result<Name> studentNameResult = Name.Create(
            studentNameFirst,
            studentNamePreferred ?? string.Empty,
            studentNameLast);

        if (studentNameResult.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(studentNameResult.Error);

        bool gradeResult = Grade.TryParse(grade, out Grade gradeValue);

        if (!gradeResult)
            return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.ValueParseError(typeof(Grade), "Grade"));

        StudentReferenceNumber? srn = null;
        if (!string.IsNullOrWhiteSpace(studentReferenceNumber))
        {
            Result<StudentReferenceNumber> srnResult = StudentReferenceNumber.Create(studentReferenceNumber);

            if (srnResult.IsFailure)
                return Result.Failure<(Application, EnrolmentStudent)>(srnResult.Error);

            srn = srnResult.Value;
        }

        DateOnly? birthDate = null;
        if (!string.IsNullOrWhiteSpace(dateOfBirth))
        {
            bool dateTimeOfBirth = DateTime.TryParse(
                dateOfBirth,
                CultureInfo.GetCultureInfo("en-AU"),
                DateTimeStyles.None,
                out DateTime parsed);

            if (dateTimeOfBirth)
                birthDate = DateOnly.FromDateTime(parsed);
            else
                return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.ValueParseError(typeof(DateOnly), "Date Of Birth"));
        }

        Gender gender = Gender.Empty;
        if (!string.IsNullOrWhiteSpace(genderString))
        {
            Gender? genderValue = Gender.FromValue(genderString);

            if (genderValue is null)
                return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.ValueParseError(typeof(Gender), "Gender"));

            gender = genderValue;
        }

        EmailAddress? studentEmail = null;
        if (!string.IsNullOrWhiteSpace(studentEmailAddress))
        {
            Result<EmailAddress> studentEmailAddressResult = EmailAddress.Create(studentEmailAddress);

            if (studentEmailAddressResult.IsFailure)
                return Result.Failure<(Application, EnrolmentStudent)>(studentEmailAddressResult.Error);

            studentEmail = studentEmailAddressResult.Value;
        }

        EnrolmentStudent student = EnrolmentStudent.Create(
            studentNameResult.Value,
            gender,
            srn,
            birthDate,
            studentEmail);

        EmailAddress? parentEmail = null;
        if (!string.IsNullOrWhiteSpace(parentEmailAddress))
        {
            Result<EmailAddress> parentEmailAddressResult = EmailAddress.Create(parentEmailAddress);

            if (parentEmailAddressResult.IsFailure)
                return Result.Failure<(Application, EnrolmentStudent)>(parentEmailAddressResult.Error);

            parentEmail = parentEmailAddressResult.Value;
        }

        if (parentEmail is null)
            return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.RequiredFieldMissing("Parent Email", row.RowNumber));

        Result<EnrolmentParent> parentLookup = ResolveParent(row, columnMapping, context, parentEmail);

        if (parentLookup.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(parentLookup.Error);

        SchoolCode? currentSchoolCode = null;
        string? currentSchool = null;
        if (!string.IsNullOrWhiteSpace(currentSchoolName))
        {
            School? foundSchool = await _schoolRepository.GetByName(currentSchoolName, cancellationToken);

            if (foundSchool is not null)
                currentSchoolCode = foundSchool.Code;

            currentSchool = currentSchoolName;
        }

        SchoolCode? destinationSchoolCode = null;
        string? destinationSchool = null;
        if (!string.IsNullOrWhiteSpace(destinationSchoolName))
        {
            School? foundSchool = await _schoolRepository.GetByName(destinationSchoolName, cancellationToken);

            if (foundSchool is null)
                return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.ValueParseError(typeof(School), "Destination School"));

            destinationSchoolCode = foundSchool.Code;
            destinationSchool = foundSchool.Name;
        }

        Result<List<(EnrolmentCourse Course, string Line)>> parsedCourses = ParseCourses(courseList);
        List<(EnrolmentCourse Course, string Line)> approvedCourses = [];

        if (parsedCourses.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(parsedCourses.Error);

        foreach ((EnrolmentCourse Course, string Line) course in parsedCourses.Value)
        {
            IEnumerable<EnrolmentCourse> validCourses = context.Period.AvailableCourses.Any()
                ? context.Period.AvailableCourses
                : EnrolmentCourse.GetOptions;

            EnrolmentCourse? foundCourse = validCourses.FirstOrDefault(entry => entry == course.Course);

            if (foundCourse is null)
                return Result.Failure<(Application, EnrolmentStudent)>(ImportErrors.ValueParseError(typeof(EnrolmentCourse), "Courses"));

            approvedCourses.Add(course);
        }

        Result<Application> application = Application.Create(
            context.Period.Id,
            student.Id,
            parentLookup.Value,
            applicationReference,
            currentSchoolCode,
            currentSchool,
            destinationSchoolCode,
            destinationSchool,
            context.Period.Program,
            gradeValue);

        if (application.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(application.Error);

        foreach (var course in approvedCourses)
            application.Value.AddCourse(course.Course, course.Line);

        student.AddParent(parentLookup.Value);
        
        RememberParent(parentEmail, parentLookup.Value);
        return (application.Value, student);
    }

    public async Task<Result<(Application Application, EnrolmentStudent Student)>> MapNewWithExistingStudent(
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        ApplicationImportContext context,
        CancellationToken cancellationToken = default)
    {
        if (context.ExistingStudent is null)
            return Result.Failure<(Application, EnrolmentStudent)>(
                ApplicationErrors.ArgumentNull(nameof(EnrolmentStudent)));

        EnrolmentStudent student = context.ExistingStudent;
        string? Get(string key) => ImportRowValueAccessor.Get(row, columnMapping, key);

        // ----- Phase 1: validate, no mutation -----
        string? grade = Get(EnrolmentApplicationImportFields.Grade);
        if (string.IsNullOrWhiteSpace(grade))
            return Result.Failure<(Application, EnrolmentStudent)>(
                ImportErrors.RequiredFieldMissing("Grade", row.RowNumber));

        if (!Grade.TryParse(grade, out Grade gradeValue))
            return Result.Failure<(Application, EnrolmentStudent)>(
                ImportErrors.ValueParseError(typeof(Grade), "Grade"));

        string? rawParentEmail = Get(EnrolmentApplicationImportFields.ParentEmailAddress);
        if (string.IsNullOrWhiteSpace(rawParentEmail))
            return Result.Failure<(Application, EnrolmentStudent)>(
                ImportErrors.RequiredFieldMissing("Parent Email", row.RowNumber));

        Result<EmailAddress> parentEmail = EmailAddress.Create(rawParentEmail);
        if (parentEmail.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(parentEmail.Error);

        Result<StudentUpdates> studentUpdates = ParseStudentUpdates(row, columnMapping, student);
        if (studentUpdates.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(studentUpdates.Error);

        Result<List<(EnrolmentCourse Course, string Line)>> courses =
            ParseAndValidateCourses(Get(EnrolmentApplicationImportFields.Subjects), context);
        if (courses.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(courses.Error);

        SchoolCode? currentSchoolCode = null;
        string? currentSchool = null;
        if (!string.IsNullOrWhiteSpace(Get(EnrolmentApplicationImportFields.CurrentSchoolName)))
        {
            School? foundSchool = await _schoolRepository.GetByName(Get(EnrolmentApplicationImportFields.CurrentSchoolName)!, cancellationToken);

            if (foundSchool is not null)
                currentSchoolCode = foundSchool.Code;

            currentSchool = Get(EnrolmentApplicationImportFields.CurrentSchoolName);
        }

        SchoolCode? destinationSchoolCode = null;
        string? destinationSchool = null;
        if (!string.IsNullOrWhiteSpace(Get(EnrolmentApplicationImportFields.DestinationSchoolName)))
        {
            School? foundSchool = await _schoolRepository.GetByName(Get(EnrolmentApplicationImportFields.DestinationSchoolName)!, cancellationToken);

            if (foundSchool is null)
                return Result.Failure<(Application, EnrolmentStudent)>(
                    ImportErrors.ValueParseError(typeof(School), "Destination School"));

            destinationSchoolCode = foundSchool.Code;
            destinationSchool = foundSchool.Name;
        }

        Result<EnrolmentParent> parent = ResolveParent(row, columnMapping, context, parentEmail.Value);
        if (parent.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(parent.Error);

        Result<Application> application = Application.Create(
            context.Period.Id, student.Id, parent.Value, Get(EnrolmentApplicationImportFields.ApplicationReference),
            currentSchoolCode, currentSchool, destinationSchoolCode, destinationSchool,
            context.Period.Program, gradeValue);

        if (application.IsFailure)
            return Result.Failure<(Application, EnrolmentStudent)>(application.Error);

        // ----- Phase 2: apply. Nothing below can fail. -----
        student.AddParent(parent.Value);
        studentUpdates.Value.ApplyTo(student);

        foreach ((EnrolmentCourse course, string line) in courses.Value)
            application.Value.AddCourse(course, line);

        RememberParent(parentEmail.Value, parent.Value);
        return (application.Value, student);
    }

    public async Task<Result> ApplyUpdates(
        (Application Application, EnrolmentStudent Student) existing,
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        ApplicationImportContext context,
        CancellationToken cancellationToken = default)
    {
        bool IsMapped(string key) => ImportRowValueAccessor.IsMapped(columnMapping, key);
        string? Get(string key) => ImportRowValueAccessor.Get(row, columnMapping, key);

        // ===== Phase 1: read and validate. Nothing is modified here. =====

        Result<StudentUpdates> studentUpdates = ParseStudentUpdates(row, columnMapping, existing.Student);
        if (studentUpdates.IsFailure)
            return Result.Failure(studentUpdates.Error);

        bool updateGrade = false;
        Grade gradeValue = default!;
        if (IsMapped(EnrolmentApplicationImportFields.Grade))
        {
            if (!Grade.TryParse(Get(EnrolmentApplicationImportFields.Grade), out gradeValue))
                return Result.Failure(ImportErrors.ValueParseError(typeof(Grade), "Grade"));

            updateGrade = true;
        }

        bool updateCurrentSchool = false;
        SchoolCode? currentSchoolCode = null;
        string? currentSchoolName = null;
        if (IsMapped(EnrolmentApplicationImportFields.CurrentSchoolName))
        {
            currentSchoolName = Get(EnrolmentApplicationImportFields.CurrentSchoolName);

            if (!string.IsNullOrWhiteSpace(currentSchoolName))
            {
                School? foundSchool = await _schoolRepository.GetByName(currentSchoolName, cancellationToken);
                currentSchoolCode = foundSchool?.Code;
            }

            updateCurrentSchool = true;
        }

        bool updateDestinationSchool = false;
        School? destinationSchool = null;
        if (IsMapped(EnrolmentApplicationImportFields.DestinationSchoolName))
        {
            string? destinationName = Get(EnrolmentApplicationImportFields.DestinationSchoolName);

            if (destinationName is not null)
            {
                destinationSchool = await _schoolRepository.GetByName(destinationName, cancellationToken);

                if (destinationSchool is null)
                    return Result.Failure(ImportErrors.ValueParseError(typeof(School), "Destination School"));

                updateDestinationSchool = true;
            }
        }

        string? newApplicationReference = IsMapped(EnrolmentApplicationImportFields.ApplicationReference)
            ? Get(EnrolmentApplicationImportFields.ApplicationReference)
            : null;

        List<(EnrolmentCourse Course, string Line)> courses = [];
        if (IsMapped(EnrolmentApplicationImportFields.Subjects))
        {
            Result<List<(EnrolmentCourse Course, string Line)>> courseResult =
                ParseAndValidateCourses(Get(EnrolmentApplicationImportFields.Subjects), context);

            if (courseResult.IsFailure)
                return Result.Failure(courseResult.Error);

            courses = courseResult.Value;
        }

        // Parent. The email is the matching key, so any mapped parent field requires it.
        bool parentFieldMapped = IsMapped(EnrolmentApplicationImportFields.ParentNameFirst)
            || IsMapped(EnrolmentApplicationImportFields.ParentNameLast)
            || IsMapped(EnrolmentApplicationImportFields.ParentPhoneNumber)
            || IsMapped(EnrolmentApplicationImportFields.MailingAddressStreet)
            || IsMapped(EnrolmentApplicationImportFields.MailingAddressTown)
            || IsMapped(EnrolmentApplicationImportFields.MailingAddressState)
            || IsMapped(EnrolmentApplicationImportFields.MailingAddressPostcode);

        if (parentFieldMapped && !IsMapped(EnrolmentApplicationImportFields.ParentEmailAddress))
            return Result.Failure(ImportErrors.RequiredFieldMissing("Parent Email", row.RowNumber));

        EmailAddress? parentEmail = null;
        EnrolmentParent? parent = null;
        ParentUpdates? parentUpdates = null;

        if (IsMapped(EnrolmentApplicationImportFields.ParentEmailAddress))
        {
            string? rawEmail = Get(EnrolmentApplicationImportFields.ParentEmailAddress);

            if (string.IsNullOrWhiteSpace(rawEmail))
                return Result.Failure(ImportErrors.RequiredFieldMissing("Parent Email", row.RowNumber));

            Result<EmailAddress> emailResult = EmailAddress.Create(rawEmail);
            if (emailResult.IsFailure)
                return Result.Failure(emailResult.Error);

            parentEmail = emailResult.Value;

            Result<EnrolmentParent> parentLookup = ResolveParent(row, columnMapping, context, parentEmail);
            if (parentLookup.IsFailure)
                return Result.Failure(parentLookup.Error);

            parent = parentLookup.Value;

            Result<ParentUpdates> parsedParentUpdates = ParseParentUpdates(row, columnMapping, parent);
            if (parsedParentUpdates.IsFailure)
                return Result.Failure(parsedParentUpdates.Error);

            parentUpdates = parsedParentUpdates.Value;
        }

        // ===== Phase 2: apply. =====

        // Application.Update* can still fail, so run them before anything else is touched.
        if (updateGrade)
        {
            Result result = existing.Application.UpdateGrade(gradeValue);
            if (result.IsFailure) return result;
        }

        if (updateCurrentSchool)
        {
            Result result = existing.Application.UpdateCurrentSchool(currentSchoolCode, currentSchoolName);
            if (result.IsFailure) return result;
        }

        if (updateDestinationSchool)
        {
            Result result = existing.Application.UpdateDestinationSchool(destinationSchool!.Code, destinationSchool.Name);
            if (result.IsFailure) return result;
        }

        if (!string.IsNullOrWhiteSpace(newApplicationReference))
        {
            Result result = existing.Application.UpdateApplicationReference(newApplicationReference);
            if (result.IsFailure) return result;
        }

        // Nothing below can fail.
        studentUpdates.Value.ApplyTo(existing.Student);

        if (parent is not null && parentEmail is not null)
        {
            existing.Application.AddParent(parent);
            existing.Student.AddParent(parent);
            parentUpdates?.ApplyTo(parent);
        }

        foreach ((EnrolmentCourse course, string line) in courses)
        {
            CourseSelection? existingCourse = existing.Application.SelectedCourses
                .FirstOrDefault(entry => entry.Course == course);

            if (existingCourse is null)
                existing.Application.AddCourse(course, line);
            else
                existing.Application.UpdateCourse(existingCourse.Course, line, existingCourse.Status);
        }

        // The row has succeeded, so later rows may now share this parent.
        if (parent is not null && parentEmail is not null)
            RememberParent(parentEmail, parent);

        return Result.Success();
    }

    private static Result<List<(EnrolmentCourse Course, string Line)>> ParseCourses(string? courseList)
    {
        List<(EnrolmentCourse, string)> parsed = [];

        if (string.IsNullOrWhiteSpace(courseList))
            return Result.Success(parsed);

        foreach (string entry in courseList.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string[] parts = entry.Split(':', 2, StringSplitOptions.TrimEntries);

            if (parts.Length != 2 || parts[1].Length == 0)
                return Result.Failure<List<(EnrolmentCourse, string)>>(ImportErrors.ValueParseError(typeof(EnrolmentCourse), "Courses"));

            EnrolmentCourse? course = EnrolmentCourse.GetOptions
                .FirstOrDefault(o => o.Value == parts[0] || o.Name == parts[0]);

            if (course is null)
                return Result.Failure<List<(EnrolmentCourse, string)>>(ImportErrors.ValueParseError(typeof(EnrolmentCourse), "Courses"));

            parsed.Add((course, parts[1]));
        }

        return Result.Success(parsed);
    }

    private Result<EnrolmentParent> ResolveParent(
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        ApplicationImportContext context,
        EmailAddress email)
    {
        string key = email.Value;

        if (_parentsByEmail.TryGetValue(key, out EnrolmentParent? cached))
            return cached;

        if (context.ExistingParents.TryGetValue(key, out EnrolmentParent? persisted))
            return persisted;

        // Unattached and uncached: only RememberParent() once the whole row has succeeded.
        return CreateParent(row, columnMapping, email);
    }

    private void RememberParent(EmailAddress email, EnrolmentParent parent) =>
        _parentsByEmail[email.Value] = parent;

    private Result<EnrolmentParent> CreateParent(
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        EmailAddress email)
    {
        string? Get(string fieldKey) => ImportRowValueAccessor.Get(row, columnMapping, fieldKey);
        
        string? parentNameFirst = Get(EnrolmentApplicationImportFields.ParentNameFirst);
        string? parentNameLast = Get(EnrolmentApplicationImportFields.ParentNameLast);
        string? parentPhoneNumber = Get(EnrolmentApplicationImportFields.ParentPhoneNumber);
        string? mailingAddressStreet = Get(EnrolmentApplicationImportFields.MailingAddressStreet);
        string? mailingAddressTown = Get(EnrolmentApplicationImportFields.MailingAddressTown);
        string? mailingAddressState = Get(EnrolmentApplicationImportFields.MailingAddressState);
        string? mailingAddressPostcode = Get(EnrolmentApplicationImportFields.MailingAddressPostcode);

        Name? parentName = null;
        if (!string.IsNullOrWhiteSpace(parentNameFirst) && !string.IsNullOrWhiteSpace(parentNameLast))
        {
            Result<Name> parentNameResult = Name.Create(
                parentNameFirst,
                string.Empty,
                parentNameLast);

            if (parentNameResult.IsFailure)
                return Result.Failure<EnrolmentParent>(parentNameResult.Error);

            parentName = parentNameResult.Value;
        }

        PhoneNumber? parentPhone = null;
        if (!string.IsNullOrWhiteSpace(parentPhoneNumber))
        {
            Result<PhoneNumber> parentPhoneNumberResult = PhoneNumber.Create(parentPhoneNumber);

            if (parentPhoneNumberResult.IsFailure)
                return Result.Failure<EnrolmentParent>(parentPhoneNumberResult.Error);

            parentPhone = parentPhoneNumberResult.Value;
        }

        MailingAddress? address = null;
        if (!string.IsNullOrWhiteSpace(mailingAddressStreet)
            && !string.IsNullOrWhiteSpace(mailingAddressTown)
            && !string.IsNullOrWhiteSpace(mailingAddressState)
            && !string.IsNullOrWhiteSpace(mailingAddressPostcode))
        {
            Result<MailingAddress> mailingAddressResult = MailingAddress.Create(
                mailingAddressStreet,
                mailingAddressTown,
                mailingAddressState,
                mailingAddressPostcode);

            if (mailingAddressResult.IsFailure)
                return Result.Failure<EnrolmentParent>(mailingAddressResult.Error);

            address = mailingAddressResult.Value;
        }

        if (parentName is not null)
            return EnrolmentParent.Create(
                null,
                parentName,
                email,
                parentPhone,
                address);

        return Result.Failure<EnrolmentParent>(ImportErrors.RequiredFieldMissing("Parent Name", row.RowNumber));
    }

    private sealed record StudentUpdates(
    Name? Name,
    StudentReferenceNumber? Srn,
    DateOnly? DateOfBirth,
    Gender? Gender,
    EmailAddress? Email)
    {
        public void ApplyTo(EnrolmentStudent student)
        {
            if (Name is not null) student.UpdateStudentName(Name);
            if (Srn is not null) student.UpdateStudentReferenceNumber(Srn);
            if (DateOfBirth is not null) student.UpdateDateOfBirth(DateOfBirth.Value);
            if (Gender is not null) student.UpdateGender(Gender);
            if (Email is not null) student.UpdateStudentEmail(Email);
        }
    }

    private sealed record ParentUpdates(Name? Name, PhoneNumber? Phone, MailingAddress? Address)
    {
        public void ApplyTo(EnrolmentParent parent)
        {
            if (Name is not null) parent.UpdateParentName(Name);
            if (Phone is not null) parent.UpdateParentPhone(Phone);
            if (Address is not null) parent.UpdateMailingAddress(Address);
        }
    }

    // A blank cell means "no change".
    private static string? Pick(string? fromRow, string? current) =>
        string.IsNullOrWhiteSpace(fromRow) ? current : fromRow;

    private static Result<StudentUpdates> ParseStudentUpdates(
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        EnrolmentStudent current)
    {
        bool IsMapped(string key) => ImportRowValueAccessor.IsMapped(columnMapping, key);
        string? Get(string key) => ImportRowValueAccessor.Get(row, columnMapping, key);

        Name? name = null;
        if (IsMapped(EnrolmentApplicationImportFields.StudentNameFirst)
            || IsMapped(EnrolmentApplicationImportFields.StudentNameLast)
            || IsMapped(EnrolmentApplicationImportFields.StudentNamePreferred))
        {
            string? first = IsMapped(EnrolmentApplicationImportFields.StudentNameFirst)
                ? Pick(Get(EnrolmentApplicationImportFields.StudentNameFirst), current.Name.FirstName)
                : current.Name.FirstName;

            string? last = IsMapped(EnrolmentApplicationImportFields.StudentNameLast)
                ? Pick(Get(EnrolmentApplicationImportFields.StudentNameLast), current.Name.LastName)
                : current.Name.LastName;

            // A mapped preferred-name column replaces the preferred name (blank clears it);
            // an unmapped one keeps the current value.
            string? preferred = IsMapped(EnrolmentApplicationImportFields.StudentNamePreferred)
                ? Get(EnrolmentApplicationImportFields.StudentNamePreferred)
                : current.Name.PreferredName;

            Result<Name> nameResult = Name.Create(first, preferred ?? string.Empty, last);

            if (nameResult.IsFailure)
                return Result.Failure<StudentUpdates>(nameResult.Error);

            name = nameResult.Value;
        }

        StudentReferenceNumber? srn = null;
        if (IsMapped(EnrolmentApplicationImportFields.StudentReferenceNumber))
        {
            string? value = Get(EnrolmentApplicationImportFields.StudentReferenceNumber);

            if (!string.IsNullOrWhiteSpace(value))
            {
                Result<StudentReferenceNumber> srnResult = StudentReferenceNumber.Create(value);

                if (srnResult.IsFailure)
                    return Result.Failure<StudentUpdates>(srnResult.Error);

                srn = srnResult.Value;
            }
        }

        DateOnly? dateOfBirth = null;
        if (IsMapped(EnrolmentApplicationImportFields.DateOfBirth))
        {
            string? value = Get(EnrolmentApplicationImportFields.DateOfBirth);

            if (!string.IsNullOrWhiteSpace(value))
            {
                if (!DateTime.TryParse(value, CultureInfo.GetCultureInfo("en-AU"), DateTimeStyles.None, out DateTime parsed))
                    return Result.Failure<StudentUpdates>(ImportErrors.ValueParseError(typeof(DateOnly), "Date Of Birth"));

                dateOfBirth = DateOnly.FromDateTime(parsed);
            }
        }

        Gender? gender = null;
        if (IsMapped(EnrolmentApplicationImportFields.Gender))
        {
            string? value = Get(EnrolmentApplicationImportFields.Gender);

            if (!string.IsNullOrWhiteSpace(value))
            {
                Gender? genderResult = Gender.FromValue(value);

                if (genderResult is null)
                    return Result.Failure<StudentUpdates>(GenderErrors.InvalidValue);

                gender = genderResult;
            }
        }

        EmailAddress? email = null;
        if (IsMapped(EnrolmentApplicationImportFields.StudentEmailAddress))
        {
            string? value = Get(EnrolmentApplicationImportFields.StudentEmailAddress);

            if (!string.IsNullOrWhiteSpace(value))
            {
                Result<EmailAddress> emailResult = EmailAddress.Create(value);

                if (emailResult.IsFailure)
                    return Result.Failure<StudentUpdates>(emailResult.Error);

                email = emailResult.Value;
            }
        }

        return new StudentUpdates(name, srn, dateOfBirth, gender, email);
    }

    private static Result<ParentUpdates> ParseParentUpdates(
        StagedImportRow row,
        IReadOnlyDictionary<string, string?> columnMapping,
        EnrolmentParent parent)
    {
        bool IsMapped(string key) => ImportRowValueAccessor.IsMapped(columnMapping, key);
        string? FromRow(string key) => IsMapped(key) ? ImportRowValueAccessor.Get(row, columnMapping, key) : null;

        Name? name = null;
        if (IsMapped(EnrolmentApplicationImportFields.ParentNameFirst)
            || IsMapped(EnrolmentApplicationImportFields.ParentNameLast))
        {
            string? first = Pick(FromRow(EnrolmentApplicationImportFields.ParentNameFirst), parent.Name.FirstName);
            string? last = Pick(FromRow(EnrolmentApplicationImportFields.ParentNameLast), parent.Name.LastName);

            Result<Name> nameResult = Name.Create(first, string.Empty, last);

            if (nameResult.IsFailure)
                return Result.Failure<ParentUpdates>(nameResult.Error);

            name = nameResult.Value;
        }

        PhoneNumber? phone = null;
        string? phoneValue = FromRow(EnrolmentApplicationImportFields.ParentPhoneNumber);
        if (!string.IsNullOrWhiteSpace(phoneValue))
        {
            Result<PhoneNumber> phoneResult = PhoneNumber.Create(phoneValue);

            if (phoneResult.IsFailure)
                return Result.Failure<ParentUpdates>(phoneResult.Error);

            phone = phoneResult.Value;
        }

        MailingAddress? address = null;
        if (IsMapped(EnrolmentApplicationImportFields.MailingAddressStreet)
            || IsMapped(EnrolmentApplicationImportFields.MailingAddressTown)
            || IsMapped(EnrolmentApplicationImportFields.MailingAddressState)
            || IsMapped(EnrolmentApplicationImportFields.MailingAddressPostcode))
        {
            string? street = Pick(FromRow(EnrolmentApplicationImportFields.MailingAddressStreet), parent.MailingAddress?.Street);
            string? town = Pick(FromRow(EnrolmentApplicationImportFields.MailingAddressTown), parent.MailingAddress?.Town);
            string? state = Pick(FromRow(EnrolmentApplicationImportFields.MailingAddressState), parent.MailingAddress?.State);
            string? postcode = Pick(FromRow(EnrolmentApplicationImportFields.MailingAddressPostcode), parent.MailingAddress?.Postcode);

            string?[] parts = [street, town, state, postcode];
            bool anyPresent = parts.Any(p => !string.IsNullOrWhiteSpace(p));
            bool allPresent = parts.All(p => !string.IsNullOrWhiteSpace(p));

            if (anyPresent && !allPresent)
                return Result.Failure<ParentUpdates>(ImportErrors.IncompleteFieldGroup("Mailing Address"));

            if (allPresent)
            {
                Result<MailingAddress> addressResult = MailingAddress.Create(street!, town!, state!, postcode!);

                if (addressResult.IsFailure)
                    return Result.Failure<ParentUpdates>(addressResult.Error);

                address = addressResult.Value;
            }
        }

        return new ParentUpdates(name, phone, address);
    }

    // Parses, then checks against the period's available courses. Pure: no entity is touched.
    private static Result<List<(EnrolmentCourse Course, string Line)>> ParseAndValidateCourses(
        string? courseList,
        ApplicationImportContext context)
    {
        Result<List<(EnrolmentCourse Course, string Line)>> parsed = ParseCourses(courseList);

        if (parsed.IsFailure)
            return parsed;

        List<EnrolmentCourse> validCourses = (context.Period.AvailableCourses.Any()
            ? context.Period.AvailableCourses
            : EnrolmentCourse.GetOptions).ToList();

        List<(EnrolmentCourse Course, string Line)> result = [];

        foreach ((EnrolmentCourse course, string line) in parsed.Value)
        {
            EnrolmentCourse? found = validCourses.FirstOrDefault(entry => entry == course);

            if (found is null)
                return Result.Failure<List<(EnrolmentCourse Course, string Line)>>(
                    ImportErrors.ValueParseError(typeof(EnrolmentCourse), "Courses"));

            result.Add((found, line));
        }

        return result;
    }
}

