namespace Constellation.Infrastructure.Models.ApplicationImportRowMapper;

using Core.Models.EnrolmentContext.EnrolmentParent;
using Core.ValueObjects;

internal sealed record ParentUpdates(
    Name? Name, 
    PhoneNumber? Phone, 
    MailingAddress? Address)
{
    public void ApplyTo(EnrolmentParent parent)
    {
        if (Name is not null) parent.UpdateParentName(Name);
        if (Phone is not null) parent.UpdateParentPhone(Phone);
        if (Address is not null) parent.UpdateMailingAddress(Address);
    }
}