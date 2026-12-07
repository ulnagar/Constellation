namespace Constellation.Infrastructure.Identity.Authorization;

using Core.Abstractions.Services;
using Core.Models.EnrolmentContext.Application;
using Core.Models.EnrolmentContext.Offer;
using Core.Models.EnrolmentContext.Offer.Identifiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Persistence.EnrolmentContext;
using System;

public sealed class CanAccessEnrolmentFormRequirement : IAuthorizationRequirement { }

public sealed class IsParentLinkedToApplicationByRoute
    : AuthorizationHandler<CanAccessEnrolmentFormRequirement>
{
    private readonly EnrolmentDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger _logger;

    public IsParentLinkedToApplicationByRoute(
        EnrolmentDbContext context,
        ICurrentUserService currentUserService,
        ILogger logger)
    {
        _context = context;
        _currentUserService = currentUserService;
        _logger = logger.ForContext<IsParentLinkedToApplicationByRoute>();
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanAccessEnrolmentFormRequirement requirement)
    {
        if (context.Resource is not HttpContext http)
            return;

        if (!Guid.TryParse(http.GetRouteValue("offerId")?.ToString(), out Guid resource))
            return;

        OfferId offerId = OfferId.FromValue(resource);

        Guid? userId = await _currentUserService.GetUserId();
        if (userId is null)
            return;

        bool isLinkedParent = await _context
            .Set<Offer>()
            .AsNoTracking()
            .AnyAsync(offer =>
                offer.Id == offerId &&
                _context.Set<Application>().Any(application =>
                    application.Id == offer.ApplicationId &&
                    application.Parents.Any(parent => parent.EnrolmentUserId == userId)));

        if (isLinkedParent)
            context.Succeed(requirement);
        else
            _logger.Warning(
                "User {UserId} is not a parent linked to the application for offer {OfferId}",
                userId, offerId);
    }
}