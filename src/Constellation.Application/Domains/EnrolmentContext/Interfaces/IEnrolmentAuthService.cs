namespace Constellation.Application.Domains.EnrolmentContext.Interfaces;

using Core.Shared;
using Core.ValueObjects;

public interface IEnrolmentAuthService
{
    Task<Result> SendLoginTokenViaEmail(EmailAddress email, CancellationToken cancellationToken = default);
    Task<Result> SendLoginTokenViaSms(PhoneNumber number, CancellationToken cancellationToken = default);

    Task<Result> RegisterNewUser(Name name, EmailAddress emailAddress, PhoneNumber mobile, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Sends notification email to the OLD email address informing them that a change to the registered email has been requested
    /// </summary>
    Task<Result> SendEmailChangeNotification(Name parent, EmailAddress oldEmail, EmailAddress newEmail, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sends confirmation email to the NEW email address with the link needed to confirm the change
    /// </summary>
    Task<Result> SendEmailChangeConfirmationToken(Name parent, EmailAddress oldEmail, EmailAddress newEmail, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sends notification sms to the OLD phone number informing them that a change to the registered number has been requested
    /// </summary>
    Task<Result> SendMobileChangeNotification(Name name, PhoneNumber oldPhone, PhoneNumber newPhone, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sends confirmation sms to the NEW phone number with the token needed to confirm the change
    /// </summary>
    Task<Result> SendMobileChangeConfirmationToken(Name name, PhoneNumber oldPhone, PhoneNumber newPhone, CancellationToken cancellationToken = default);
}