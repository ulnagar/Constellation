namespace Constellation.Presentation.Server.Areas.Test.Pages;

using Application.Interfaces.Gateways.TeamsGateway.Notifications;
using Application.Interfaces.Services.Excel;
using Application.Models.Auth;
using BaseModels;
using Constellation.Application.Interfaces.Services;
using Constellation.Core.Models.Assets;
using Core.Abstractions.Clock;
using Core.Abstractions.Services;
using Core.Models.EnrolmentContext.Application.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Enums;
using Core.Models.EnrolmentContext.EnrolmentPeriod.Identifiers;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Core.Models.EnrolmentContext.Offer.Identifiers;
using Core.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

[Authorize(Policy = AuthPolicies.IsSiteAdmin)]
public class IndexModel : BasePageModel
{
    private readonly IMediator _mediator;
    private readonly IDateTimeProvider _dateTime;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger _logger;

    public IndexModel(
        IMediator mediator,
        IDateTimeProvider dateTime,
        ICurrentUserService currentUserService,
        ILogger logger)
    {
        _mediator = mediator;
        _dateTime = dateTime;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [ViewData] public string ActivePage => "";
    
    public async Task OnGet()
    {

    }

}