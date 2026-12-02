namespace Constellation.Core.Models.Absences.Errors;

using Shared;

public static class AbsenceIntegrationErrors
{
    public static readonly Error NoAbsencesDetected = new(
        "Absences.Notifications.Parents.NoAbsencesDetected",
        "Could not send notification to parents as no absences were selected");
}