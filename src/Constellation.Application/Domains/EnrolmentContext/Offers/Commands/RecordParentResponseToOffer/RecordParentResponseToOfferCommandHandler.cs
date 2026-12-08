namespace Constellation.Application.Domains.EnrolmentContext.Offers.Commands.RecordParentResponseToOffer;

using Abstractions.Messaging;
using Application.Interfaces.Gateways.TeamsGateway.Notifications;
using Application.Interfaces.Services;
using Constellation.Application.Domains.EnrolmentContext.Interfaces;
using Constellation.Core.Models.EnrolmentContext.Offer;
using Constellation.Core.Models.EnrolmentContext.Offer.Errors;
using Constellation.Core.Models.EnrolmentContext.Offer.Repositories;
using Core.Models.EnrolmentContext.Application;
using Core.Models.EnrolmentContext.Application.Repositories;
using Core.Models.EnrolmentContext.Offer.Enums;
using Core.Shared;
using Serilog;

internal sealed class RecordParentResponseToOfferCommandHandler
    : ICommandHandler<RecordParentResponseToOfferCommand>
{
    private readonly IEnrolmentOfferRepository _offerRepository;
    private readonly IEnrolmentApplicationRepository _applicationRepository;
    private readonly IEnrolmentUnitOfWork _unitOfWork;
    private readonly ITeamsNotificationService _notificationService;
    private readonly ILogger _logger;

    public RecordParentResponseToOfferCommandHandler(
        IEnrolmentOfferRepository offerRepository,
        IEnrolmentApplicationRepository applicationRepository,
        IEnrolmentUnitOfWork unitOfWork,
        ITeamsNotificationService notificationService,
        ILogger logger)
    {
        _offerRepository = offerRepository;
        _applicationRepository = applicationRepository;
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _logger = logger
            .ForContext<RecordParentResponseToOfferCommand>();
    }

    public async Task<Result> Handle(RecordParentResponseToOfferCommand request, CancellationToken cancellationToken)
    {
        Offer? offer = await _offerRepository.GetById(request.OfferId, cancellationToken);

        if (offer is null)
        {
            _logger
                .ForContext(nameof(RecordParentResponseToOfferCommand), request, true)
                .ForContext(nameof(Error), EnrolmentOfferErrors.NotFound(request.OfferId), true)
                .Warning("Failed to update Offer with parent response");

            return Result.Failure(EnrolmentOfferErrors.NotFound(request.OfferId));
        }

        Result update = offer.Respond(request.Response, request.CourtOrder, request.HealthConditions, request.RequestLaptop);

        if (update.IsFailure)
        {
            _logger
                .ForContext(nameof(RecordParentResponseToOfferCommand), request, true)
                .ForContext(nameof(Error), update.Error, true)
                .Warning("Failed to update Offer with parent response");

            return Result.Failure(update.Error);
        }

        await _unitOfWork.CompleteAsync(cancellationToken);

        if (request.Response == ResponseStatus.Declined)
        {
            Application? application = await _applicationRepository.GetApplicationById(offer.ApplicationId, cancellationToken);

            if (application is null)
                return Result.Success();

            EnrolmentNotificationDetails details = new(application.StudentName, application.Program, application.PeriodId, application.Id, offer.Id);

            await _notificationService.SendOfferDeclinedNotification(
                details,
                application.SelectedCourses.Any()
                    ? string.Join(", ", application.SelectedCourses.Select(course => course.Course.Name)) 
                    : string.Empty,
                offer.RespondedAt ?? DateTimeOffset.UtcNow, 
                cancellationToken);
        }

        return Result.Success();
    }
}
