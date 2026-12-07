namespace Constellation.Presentation.Server.Areas.Test.Pages;

using Application.Interfaces.Gateways.TeamsGateway.Notifications;
using Application.Interfaces.Services.Excel;
using Application.Models.Auth;
using BaseModels;
using Constellation.Application.Interfaces.Services;
using Core.Abstractions.Clock;
using Core.Abstractions.Services;
using Core.Models.EnrolmentContext.Application.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Enums;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Identifiers;
using Core.Models.EnrolmentContext.Offer.Identifiers;
using Core.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

[Authorize(Policy = AuthPolicies.IsSiteAdmin)]
public class IndexModel : BasePageModel
{
    private readonly IMediator _mediator;
    private readonly ITeamsNotificationService _service;
    private readonly IDateTimeProvider _dateTime;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger _logger;

    public IndexModel(
        IMediator mediator,
        ITeamsNotificationService service,
        IDateTimeProvider dateTime,
        ICurrentUserService currentUserService,
        ILogger logger)
    {
        _mediator = mediator;
        _service = service;
        _dateTime = dateTime;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [ViewData] public string ActivePage => "";
    
    public async Task OnGet()
    {
        var offerId = OfferId.FromValue(new Guid("02F535BB-0551-4AE8-B31F-253067185B25"));
        var applicationId = ApplicationId.FromValue(new Guid("01A23932-BA07-7033-8BF0-46261920F519"));
        var periodId = EnrolmentPeriodId.FromValue(new Guid("01A2392E-B961-710B-9939-2359AD2CFF75"));
        var student = Name.Create("Kell", "Kell", "Tisdall");

        var details = new EnrolmentNotificationDetails(student.Value, Program.OpportunityClass, periodId, applicationId, offerId);

        //await _service.SendOfferDeclinedNotification(
        //    details,
        //    string.Empty,
        //    DateTimeOffset.UtcNow);

        await _service.SendChangedApplicationDataNotification(
            details,
            DateTimeOffset.UtcNow,
            [
                new FieldChange
                {
                    Label = "Destination School",
                    Before = "The Channon Public School",
                    After = "Winmalee High School"
                },
                new FieldChange { Label = "Destination School Code", Before = "1548", After = "1234" }
            ]);

        //await _service.SendLapsedOfferDigestNotification(
        //    _dateTime.Today,
        //    [details]);
    }

}