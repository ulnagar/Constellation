namespace Constellation.Infrastructure.Services;

using Application.Abstractions;
using Application.Domains.EnrolmentContext.Interfaces;
using Application.Extensions;
using Application.Interfaces.Services;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Core.Models.EnrolmentContext.EnrolmentUser.Errors;
using Core.Shared;
using Core.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System;

internal sealed class EnrolmentAuthService
    : IEnrolmentAuthService
{
    private readonly UserManager<EnrolmentUser> _userManager;
    private readonly SignInManager<EnrolmentUser> _signInManager;
    private readonly IEmailService _emailService;
    private readonly ISMSService _smsService;
    private readonly ILogger _logger;

    public EnrolmentAuthService(
        UserManager<EnrolmentUser> userManager,
        SignInManager<EnrolmentUser> signInManager,
        IEmailService emailService,
        ISMSService smsService,
        ILogger logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger
            .ForContext<EnrolmentAuthService>();
    }

    public async Task<Result> SendLoginTokenViaEmail(EmailAddress email, CancellationToken cancellationToken = default)
    {
        EnrolmentUser? user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            _logger
                .ForContext(nameof(EmailAddress), email)
                .ForContext(nameof(Error), EnrolmentUserErrors.NotFoundByEmail(email), true)
                .Warning("Failed to send login token via email");

            return Result.Failure(EnrolmentUserErrors.NotFoundByEmail(email));
        }

        if (!user.EmailConfirmed)
            return await SendEmailConfirmationToken(user, cancellationToken);

        return await SendEmailLoginToken(user, cancellationToken);
    }

    public Task<Result> SendLoginTokenViaSms(PhoneNumber number, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<Result> RegisterNewUser(
        Name name,
        EmailAddress emailAddress,
        PhoneNumber mobile,
        CancellationToken cancellationToken = default)
    {
        EnrolmentUser? user = await _userManager.FindByEmailAsync(emailAddress);

        if (user is not null && user.EmailConfirmed)
            return await SendEmailLoginToken(user, cancellationToken);

        if (user is null)
        {
            user = new EnrolmentUser()
            {
                UserName = emailAddress,
                Email = emailAddress,
                Name = name
            };

            IdentityResult result = await _userManager.CreateAsync(user);

            if (!result.Succeeded)
            {
                _logger
                    .ForContext(nameof(Name), name, true)
                    .ForContext(nameof(EmailAddress), emailAddress, true)
                    .ForContext(nameof(IdentityResult), result, true)
                    .Warning("Failed to create new user");

                return Result.Failure(Error.FromIdentityResult(result));
            }

            if (mobile != PhoneNumber.Empty)
            {
                Result mobileChange = await InitiatePhoneNumberChange(user, PhoneNumber.Empty, mobile, cancellationToken);

                if (mobileChange.IsFailure)
                {
                    _logger
                        .ForContext(nameof(Name), name, true)
                        .ForContext(nameof(PhoneNumber), mobile, true)
                        .ForContext(nameof(Error), mobileChange.Error, true)
                        .Warning("Failed to create new user");

                    return Result.Failure(mobileChange.Error);
                }
            }
        }

        return await SendEmailConfirmationToken(user, cancellationToken);
    }

    public async Task<Result> InitiateEmailAddressChange(
        EnrolmentUser user,
        EmailAddress oldEmail, 
        EmailAddress newEmail,
        CancellationToken cancellationToken = default)
    {
        
    }

    public async Task<Result> InitiatePhoneNumberChange(
        EnrolmentUser user,
        PhoneNumber oldPhone, 
        PhoneNumber newPhone,
        CancellationToken cancellationToken = default)
    {
        if (oldPhone != PhoneNumber.Empty)
        {
            // Send notice to old phone number
        }

        // Send token to new phone number

        string token = await _userManager.GenerateChangePhoneNumberTokenAsync(user, string.Empty);

        Result smsResult = await _smsService.
    }

    private async Task<Result> SendEmailConfirmationToken(
        EnrolmentUser user, 
        CancellationToken cancellationToken = default)
    {
        string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        string link = QueryHelpers.AddQueryString(
            $"{AppConstants.BaseUrl}/Enrolments/Account/Confirm",
            new Dictionary<string, string?> { ["handler"] = "EmailAddress", ["userId"] = user.Id.ToString(), ["token"] = token });

        EmailAddress email = EmailAddress.FromValue(user.Email);

        Result emailResult = await _emailService.SendRegistrationConfirmationEmail(user.Name, email, link, cancellationToken);

        if (emailResult.IsFailure)
        {
            _logger
                .ForContext(nameof(Name), user.Name, true)
                .ForContext("Token", token)
                .ForContext(nameof(Error), emailResult.Error, true)
                .Error("Failed to send registration confirmation email");
        }

        return Result.Success();
    }

    private async Task<Result> SendEmailChangeToken(
        EnrolmentUser user,
        CancellationToken cancellationToken = default)
    {
        string token = await _userManager.GenerateChangeEmailTokenAsync(user, user.PendingEmail.Value);

        string link = QueryHelpers.AddQueryString(
            $"{AppConstants.BaseUrl}/Enrolments/Account/Confirm",
            new Dictionary<string, string?> { ["handler"] = "EmailChange", ["userId"] = user.Id.ToString(), ["token"] = token });

        EmailAddress email = EmailAddress.FromValue(user.Email);

        Result emailResult = await _emailService.SendRegistrationConfirmationEmail(user.Name, email, link, cancellationToken);

        if (emailResult.IsFailure)
        {
            _logger
                .ForContext(nameof(Name), user.Name, true)
                .ForContext("Token", token)
                .ForContext(nameof(Error), emailResult.Error, true)
                .Error("Failed to send registration confirmation email");
        }

        return Result.Success();
    }

    private async Task<Result> SendEmailLoginToken(
        EnrolmentUser user,
        CancellationToken cancellationToken = default)
    {
        string token = await _userManager.GenerateEmailLoginTokenAsync(user);

        // Create login url with embedded token
        string link = QueryHelpers.AddQueryString(
            $"{AppConstants.BaseUrl}/Enrolments/Account/Confirm",
            new Dictionary<string, string?> { ["handler"] = "EmailLogin", ["userId"] = user.Id.ToString(), ["token"] = token });

        EmailAddress email = EmailAddress.FromValue(user.Email);

        Result emailResult = await _emailService.SendEnrolmentPortalLoginEmail(user.Name, link, email, cancellationToken);

        if (emailResult.IsFailure)
        {
            _logger
                .ForContext(nameof(Name), user.Name, true)
                .ForContext("Token", token)
                .ForContext(nameof(Error), emailResult.Error, true)
                .Error("Failed to send login email");
        }

        return Result.Success();
    }
}
