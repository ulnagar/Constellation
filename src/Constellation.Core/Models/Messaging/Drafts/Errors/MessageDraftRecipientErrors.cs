namespace Constellation.Core.Models.Messaging.Drafts.Errors;

using Shared;

public static class MessageDraftRecipientErrors
{
    public static readonly Error DuplicateEmailFound = new(
        "MessageDraft.AddRecipient.DuplicateEmailFound",
        "A recipient already exists with the same email");

    public static readonly Error DuplicatePhoneNumberFound = new(
        "MessageDraft.AddRecipient.DuplicatePhoneNumberFound",
        "A recipient already exists with the same phone number");

    public static readonly Error NotFound = new(
        "MessageDraft.RemoveRecipient.NotFound",
        "Recipient was not found in the draft to remove");
}