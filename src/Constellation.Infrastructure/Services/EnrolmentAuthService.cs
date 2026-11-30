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
    private readonly ILogger _logger;

    public EnrolmentAuthService(
        UserManager<EnrolmentUser> userManager,
        SignInManager<EnrolmentUser> signInManager,
        IEmailService emailService,
        ILogger logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _emailService = emailService;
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

            if (mobile != PhoneNumber.Empty)
                user.PhoneNumber = mobile.ToString(PhoneNumber.Format.None);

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
        }

        return await SendEmailConfirmationToken(user, cancellationToken);
    }

    private async Task<Result> SendEmailConfirmationToken(
        EnrolmentUser user, 
        CancellationToken cancellationToken = default)
    {
        string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

        string link = QueryHelpers.AddQueryString(
            $"{AppConstants.BaseUrl}/Enrolments/Account/Confirm",
            new Dictionary<string, string?> { ["userId"] = user.Id.ToString(), ["token"] = token });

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
            new Dictionary<string, string?> { ["userId"] = user.Id.ToString(), ["token"] = token });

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
