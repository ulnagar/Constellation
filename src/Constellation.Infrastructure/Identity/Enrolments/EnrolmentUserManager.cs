namespace Constellation.Infrastructure.Identity.Enrolments;

using Application.Domains.EnrolmentContext.Helpers;
using Constellation.Core.Shared;
using Core.Models.EnrolmentContext.EnrolmentUser;
using Core.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Operators;

public sealed class EnrolmentUserManager : UserManager<EnrolmentUser>
{
    public EnrolmentUserManager(
        IUserStore<EnrolmentUser> store, 
        IOptions<IdentityOptions> optionsAccessor, 
        IPasswordHasher<EnrolmentUser> passwordHasher, 
        IEnumerable<IUserValidator<EnrolmentUser>> userValidators, 
        IEnumerable<IPasswordValidator<EnrolmentUser>> passwordValidators, 
        ILookupNormalizer keyNormalizer, 
        IdentityErrorDescriber errors, 
        IServiceProvider services, 
        ILogger<UserManager<EnrolmentUser>> logger) 
        : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
    {
    }

    public override Task<string> GenerateEmailConfirmationTokenAsync(EnrolmentUser user) =>
        GenerateUserTokenAsync(user, EnrolmentsIdentityConstants.EmailTokenProvider, EnrolmentsIdentityConstants.EmailConfirmationToken);

    public override async Task<IdentityResult> ConfirmEmailAsync(EnrolmentUser user, string token)
    {
        if (!await VerifyUserTokenAsync(user, EnrolmentsIdentityConstants.EmailTokenProvider, EnrolmentsIdentityConstants.EmailConfirmationToken, token))
            return IdentityResult.Failed(ErrorDescriber.InvalidToken());

        user.ConfirmEmail();

        return await UpdateAsync(user);
    }

    public override Task<string> GenerateChangeEmailTokenAsync(EnrolmentUser user, string newEmail) =>
        GenerateUserTokenAsync(
            user, 
            EnrolmentsIdentityConstants.EmailTokenProvider, 
            EmailPurpose(user.PendingEmail.Value));

    public override async Task<IdentityResult> ChangeEmailAsync(EnrolmentUser user, string newEmail, string token)
    {
        if (!await VerifyUserTokenAsync(
                user, 
                EnrolmentsIdentityConstants.EmailTokenProvider, 
                EmailPurpose(user.PendingEmail.Value),
                token))
            return IdentityResult.Failed(ErrorDescriber.InvalidToken());

        Result result = user.ConfirmEmailChange();
        if (result.IsFailure)
            return IdentityResult.Failed(ErrorDescriber.InvalidEmail(newEmail));

        user.SecurityStamp = Guid.NewGuid().ToString();
        
        return await UpdateAsync(user);
    }

    public override Task<string> GenerateChangePhoneNumberTokenAsync(EnrolmentUser user, string phoneNumber) =>
        GenerateUserTokenAsync(
            user, 
            EnrolmentsIdentityConstants.PhoneTokenProvider, 
            PhonePurpose(user.PendingPhone.ToString(PhoneNumber.Format.None)));

    public override async Task<IdentityResult> ChangePhoneNumberAsync(EnrolmentUser user, string phoneNumber,
        string token)
    {
        if (!await VerifyUserTokenAsync(
                user, 
                EnrolmentsIdentityConstants.PhoneTokenProvider, 
                PhonePurpose(user.PendingPhone.ToString(PhoneNumber.Format.None)),
                token))
            return IdentityResult.Failed(ErrorDescriber.InvalidToken());

        Result result = user.ConfirmPhoneChange();

        if (result.IsFailure)
            return IdentityResult.Failed(ErrorDescriber.InvalidToken());
        
        return await UpdateAsync(user);
    }

    private string EmailPurpose(string email) =>
        $"{EnrolmentsIdentityConstants.EmailChangeToken}:{NormalizeEmail(email)}";

    private static string PhonePurpose(string phoneNumber)
    {
        Result<PhoneNumber> parsed = PhoneNumber.Create(phoneNumber);

        if (parsed.IsFailure)
            throw new ArgumentException("Not a valid phone number.", nameof(phoneNumber));

        return $"{EnrolmentsIdentityConstants.PhoneChangeToken}:{parsed.Value.ToString(PhoneNumber.Format.None)}";
    }
}