namespace Constellation.Core.Models.Messaging.Drafts.Errors;

using Shared;

public static class MessageDraftErrors
{
    public static readonly Error NotFound = new(
        "MessageDraft.NotFound",
        "Could not find a draft for the user");

    public static readonly Error InvalidSender = new(
        "MessageDraft.InvalidSender",
        "The sender provided is not valid");
}