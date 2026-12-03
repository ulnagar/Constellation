namespace Constellation.Infrastructure.Persistence.EnrolmentContext.Repositories;

using Constellation.Core.Models.EnrolmentContext.EnrolmentParent.Identifiers;
using Core.Models.EnrolmentContext.Application;
using Core.Models.EnrolmentContext.Application.Repositories;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentStudent.Identifiers;
using Microsoft.EntityFrameworkCore;
using ApplicationId = Core.Models.EnrolmentContext.Application.Identifiers.ApplicationId;

internal sealed class EnrolmentApplicationRepository : IEnrolmentApplicationRepository
{
    private readonly EnrolmentDbContext _context;

    public EnrolmentApplicationRepository(
        EnrolmentDbContext context)
    {
        _context = context;
    }

    public async Task<List<Application>> GetAll(
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .ToListAsync(cancellationToken);

    public async Task<Application?> GetApplicationById(
        ApplicationId id,
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .FirstOrDefaultAsync(
                application => application.Id == id,
                cancellationToken);


    public async Task<Application?> GetApplicationByReference(
        EnrolmentPeriodId periodId,
        string reference,
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .FirstOrDefaultAsync(entry =>
                    entry.PeriodId == periodId &&
                    entry.ApplicationReference == reference,
                cancellationToken);

    public async Task<Application?> GetApplicationByStudentId(
        EnrolmentPeriodId periodId,
        EnrolmentStudentId studentId,
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .FirstOrDefaultAsync(entry =>
                    entry.PeriodId == periodId &&
                    entry.StudentId == studentId,
                cancellationToken);

    public async Task<List<Application>> GetApplicationFromStudentId(
        EnrolmentPeriodId periodId,
        List<EnrolmentStudentId> studentIds,
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .Where(entry =>
                entry.PeriodId == periodId &&
                studentIds.Contains(entry.StudentId))
            .ToListAsync(cancellationToken);

    public async Task<List<Application>> GetApplicationsByParent(
        EnrolmentParentId parentId,
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .Where(application => application.Parents.Any(parent => parent.Id == parentId))
            .ToListAsync(cancellationToken);

    public async Task<List<Application>> GetApplicationsByPeriod(
        EnrolmentPeriodId id,
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .Where(entry => entry.PeriodId == id)
            .ToListAsync(cancellationToken);

    public async Task<List<Application>> GetListFromIds(
        List<ApplicationId> ids,
        CancellationToken cancellationToken = default) =>
        await _context
            .Set<Application>()
            .Where(application => ids.Contains(application.Id))
            .ToListAsync(cancellationToken);

    public void Insert(Application application) => _context.Set<Application>().Add(application);
}