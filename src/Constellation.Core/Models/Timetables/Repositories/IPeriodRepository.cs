namespace Constellation.Core.Models.Timetables.Repositories;

using Constellation.Core.Models.Offerings.Identifiers;
using Constellation.Core.Models.Timetables.ValueObjects;
using Enums;
using Identifiers;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Tutorials.Identifiers;

public interface IPeriodRepository
{
    Task<double> TotalDurationForCollectionOfPeriods(ICollection<PeriodId> periodIds, CancellationToken cancellationToken = default);
    Task<List<Period>> GetByDayAndOfferingId(int day, OfferingId offeringId, CancellationToken cancellationToken = default);
    Task<List<Period>> GetAll(CancellationToken cancellationToken = default);
    Task<List<Period>> GetAllFromTimetable(ICollection<Timetable> timetables, CancellationToken cancellationToken = default);
    Task<List<Period>> GetForTutorialOnDay(TutorialId tutorialId, DateOnly absenceDate, PeriodWeek week, PeriodDay day, CancellationToken cancellationToken = default);
    Task<List<Period>> GetForOfferingOnDay(OfferingId offeringId, DateTime absenceDate, PeriodWeek week, PeriodDay day, CancellationToken cancellationToken = default);
    Task<List<Period>> GetForOfferingOnDay(OfferingId offeringId, DateOnly absenceDate, PeriodWeek week, PeriodDay day, CancellationToken cancellationToken = default);
    Task<Period?> GetById(PeriodId id, CancellationToken cancellationToken = default);
    Task<List<Period>> GetListFromIds(ICollection<PeriodId> periodIds, CancellationToken cancellationToken = default);
    Task<List<Period>> GetCurrent(CancellationToken cancellationToken = default);
    Task<List<Period>> GetByWeekAndDay(PeriodWeek week, PeriodDay day, CancellationToken cancellationToken = default);
    Task<Period?> GetByPeriodCode(string code, CancellationToken cancellationToken = default);
    Task<List<Period>> GetByDayNumber(int dayNumber, CancellationToken cancellationToken = default);
    void Insert(Period period);
}