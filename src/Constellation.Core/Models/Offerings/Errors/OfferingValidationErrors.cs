namespace Constellation.Core.Models.Offerings.Errors;

using Shared;

public static class OfferingValidationErrors
{
    public static readonly Error StartDateAfterEndDate = new(
        "Offerings.Offering.Validation.StartDate",
        "Start Date cannot be after the End Date");

    public static readonly Error EndDateInPast = new(
        "Offerings.Offering.Validation.EndDate",
        "End Date cannot be in the past");
}