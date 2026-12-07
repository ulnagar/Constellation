namespace Constellation.Application.Interfaces.Gateways.TeamsGateway.Notifications;

using Core.Models.EnrolmentContext.Application.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Enums;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Identifiers;
using Core.Models.EnrolmentContext.Offer.Identifiers;
using Core.ValueObjects;

public sealed record EnrolmentNotificationDetails(
    Name Student,
    Program Program,
    EnrolmentPeriodId PeriodId,
    ApplicationId ApplicationId,
    OfferId OfferId);