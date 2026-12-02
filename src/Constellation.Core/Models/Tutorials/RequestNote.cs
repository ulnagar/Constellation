#nullable enable
namespace Constellation.Core.Models.Tutorials;

using Enums;
using Identifiers;
using System;

public sealed class RequestNote
{
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private RequestNote() { }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    private RequestNote(
        RequestId requestId,
        string message,
        RequestNoteAction action,
        string submittedBy,
        DateTime submittedAt)
    {
        Id = new();
        RequestId = requestId;
        Message = message;
        Action = action;
        SubmittedBy = submittedBy;
        SubmittedAt = submittedAt;
    }

    public RequestNoteId Id { get; private set; }
    public RequestId RequestId { get; private set; }
    public string Message { get; private set; }
    public RequestNoteAction Action { get; private set; }
    public string SubmittedBy { get; private set; }
    public DateTime SubmittedAt { get; private set; }
    
    internal static RequestNote Create(
        RequestId requestId,
        string message,
        RequestNoteAction action,
        string submittedBy,
        DateTime submittedAt)
    {
        RequestNote note = new(
            requestId,
            message, 
            action,
            submittedBy, 
            submittedAt);

        return note;
    }
}