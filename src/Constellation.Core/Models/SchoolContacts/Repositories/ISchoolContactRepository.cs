namespace Constellation.Core.Models.SchoolContacts.Repositories;

using Core.Enums;
using Enums;
using SchoolContacts;
using Identifiers;
using Models.Identifiers;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ValueObjects;

public interface ISchoolContactRepository
{
    Task<List<SchoolContact>> GetAll(CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetAllWithRole(CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetAllWithoutRole(CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetAllActive(CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetPrincipalsForSchool(SchoolCode schoolCode, CancellationToken cancellationToken = default);
    Task<SchoolContact?> GetWithRolesByEmailAddress(EmailAddress emailAddress, CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetWithRolesBySchool(SchoolCode schoolCode, CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetByGrade(Grade grade, CancellationToken cancellationToken = default);
    Task<SchoolContact?> GetByPhoneNumber(PhoneNumber number, CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetBySchoolAndRole(SchoolCode schoolCode, Position selectedRole, CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetBySchoolAndRole(ICollection<SchoolCode> schoolCodes, Position selectedRole, CancellationToken cancellationToken = default);
    Task<SchoolContact?> GetById(SchoolContactId contactId, CancellationToken cancellationToken = default);
    Task<SchoolContact?> GetByNameAndSchool(string name, SchoolCode schoolCode, CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetAllByRole(Position selectedRole, CancellationToken cancellationToken = default);
    Task<List<SchoolContact>> GetActiveByRole(Position selectedRole, CancellationToken cancellationToken = default);
    void Insert(SchoolContact schoolContact);
}