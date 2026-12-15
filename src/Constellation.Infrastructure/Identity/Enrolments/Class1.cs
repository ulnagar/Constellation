namespace Constellation.Infrastructure.Identity.Enrolments;

using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

/// <summary>
/// Options for <see cref="AlphanumericCodeTokenProvider{TUser}"/>.
/// </summary>
public sealed class AlphanumericCodeTokenProviderOptions
{
    /// <summary>
    /// Base64-encoded HMAC secret, at least 32 bytes. Keep it in a secret store, not in source control.
    /// Changing it invalidates every outstanding code.
    /// </summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>
    /// Length of one time window. A code is valid for the window it was issued in and the one after it,
    /// so its lifetime is between one and two windows.
    /// </summary>
    public TimeSpan Window { get; set; } = TimeSpan.FromMinutes(5);
}

/// <summary>
/// Issues six-character codes (no 0/O/1/I/L) derived from a server secret, the user id, the purpose and the
/// current time window. The user's security stamp plays no part, so rotating it does not affect codes.
/// </summary>
/// <remarks>
/// The provider is stateless. That means a code is not single-use and failed attempts are not counted:
/// callers must clear the pending change after success and rate-limit attempts themselves.
/// </remarks>
public sealed class AlphanumericCodeTokenProvider<TUser> : IUserTwoFactorTokenProvider<TUser>
    where TUser : class
{
    // 31 symbols, so six characters give 31^6 (about 887 million) combinations.
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    private const int CodeLength = 6;
    private const int MaxInputLength = 64;

    private readonly byte[] _secret;
    private readonly long _windowSeconds;
    private readonly TimeProvider _time;

    public AlphanumericCodeTokenProvider(
        IOptions<AlphanumericCodeTokenProviderOptions> options,
        TimeProvider? timeProvider = null)
    {
        AlphanumericCodeTokenProviderOptions settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.Secret))
            throw new InvalidOperationException("AlphanumericCodeTokenProviderOptions.Secret is not configured.");

        _secret = Convert.FromBase64String(settings.Secret);

        if (_secret.Length < 32)
            throw new InvalidOperationException("AlphanumericCodeTokenProviderOptions.Secret must be at least 32 bytes.");

        if (settings.Window < TimeSpan.FromSeconds(30))
            throw new InvalidOperationException("AlphanumericCodeTokenProviderOptions.Window must be at least 30 seconds.");

        _windowSeconds = (long)settings.Window.TotalSeconds;
        _time = timeProvider ?? TimeProvider.System;
    }

    public async Task<string> GenerateAsync(string purpose, UserManager<TUser> manager, TUser user)
    {
        string userId = await manager.GetUserIdAsync(user);

        return ComputeCode(userId, purpose, CurrentWindow());
    }

    public async Task<bool> ValidateAsync(string purpose, string token, UserManager<TUser> manager, TUser user)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > MaxInputLength)
            return false;

        // Be forgiving about how the code was typed from the SMS.
        string candidate = token.Replace(" ", string.Empty).Replace("-", string.Empty).ToUpperInvariant();

        if (candidate.Length != CodeLength)
            return false;

        string userId = await manager.GetUserIdAsync(user);
        long window = CurrentWindow();

        // Evaluate both windows every time so timing does not reveal which one matched.
        bool matchesCurrent = FixedTimeEquals(candidate, ComputeCode(userId, purpose, window));
        bool matchesPrevious = FixedTimeEquals(candidate, ComputeCode(userId, purpose, window - 1));

        return matchesCurrent | matchesPrevious;
    }

    public Task<bool> CanGenerateTwoFactorTokenAsync(UserManager<TUser> manager, TUser user) =>
        Task.FromResult(true);

    private long CurrentWindow() =>
        _time.GetUtcNow().ToUnixTimeSeconds() / _windowSeconds;

    private string ComputeCode(string userId, string purpose, long window)
    {
        // Length-prefix the fields so ("ab", "c") and ("a", "bc") cannot produce the same message.
        byte[] message = Encoding.UTF8.GetBytes($"{userId.Length}:{userId}|{purpose.Length}:{purpose}|{window}");
        byte[] hash = HMACSHA256.HashData(_secret, message);

        // First 8 bytes -> 64-bit number -> six base-31 symbols. The modulo bias is negligible at this size.
        ulong value = BinaryPrimitives.ReadUInt64BigEndian(hash);
        Span<char> code = stackalloc char[CodeLength];

        for (int i = CodeLength - 1; i >= 0; i--)
        {
            code[i] = Alphabet[(int)(value % (ulong)Alphabet.Length)];
            value /= (ulong)Alphabet.Length;
        }

        return new string(code);
    }

    private static bool FixedTimeEquals(string left, string right) =>
        CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(left), Encoding.ASCII.GetBytes(right));
}