namespace Constellation.Application.Domains.EnrolmentContext.EnrolmentParent.Commands.UpdateEnrolmentParent;

using Abstractions.Messaging;
using Core.Models.EnrolmentContext.EnrolmentParent.Identifiers;
using Core.ValueObjects;

public sealed record UpdateEnrolmentParentCommand(
    EnrolmentParentId ParentId,
    string FirstName,
    string LastName,
    EmailAddress Email,
    PhoneNumber? Mobile)
    : ICommand;
