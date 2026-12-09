namespace Constellation.Core.Tests.Unit.ValueObjects;

using Constellation.Core.Errors;
using Constellation.Core.Shared;
using Constellation.Core.ValueObjects;
using Newtonsoft.Json;
using System;
using Xunit;

public class PhoneNumberTests
{
    // ------------------------------------------------------------------ Create: empty input

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\r\n")]
    public void Create_NullOrWhitespace_ReturnsNumberEmpty(string? input) =>
        AssertRejected(input, PhoneNumberErrors.NumberEmpty);

    // ------------------------------------------------------------------ Create: accepted input

    [Theory]
    [InlineData("0412345678", "0412345678")]        // already canonical
    [InlineData("0412 345 678", "0412345678")]
    [InlineData("04 1234 5678", "0412345678")]
    [InlineData("  0412345678  ", "0412345678")]
    [InlineData("+61412345678", "0412345678")]
    [InlineData("+61 412 345 678", "0412345678")]
    [InlineData("61412345678", "0412345678")]
    [InlineData("0298765432", "0298765432")]
    [InlineData("02 9876 5432", "0298765432")]
    [InlineData("+61 2 9876 5432", "0298765432")]
    [InlineData("0398765432", "0398765432")]
    [InlineData("0798765432", "0798765432")]
    [InlineData("0898765432", "0898765432")]
    public void Create_ValidInput_NormalisesToTenDigitNationalFormat(string input, string expected) =>
        Assert.Equal(expected, AssertAccepted(input).Value);

    [Theory]
    [InlineData("98765432", "0298765432")]
    [InlineData("9876 5432", "0298765432")]
    public void Create_EightDigits_AssumesSydneyLandlineAreaCode(string input, string expected) =>
        Assert.Equal(expected, AssertAccepted(input).Value);

    [Fact]
    public void Create_EightDigitMobilePrefix_Quirk_BecomesLandline()
    {
        // "0412 3456" is plainly a truncated mobile, but it is 8 characters long so "02" is prepended.
        Assert.Equal("0204123456", AssertAccepted("04123456").Value);
    }

    [Fact]
    public void Create_PlusSignInTheMiddle_Quirk_IsStripped()
    {
        // Every '+' is removed wherever it appears, not just a leading one.
        Assert.Equal("0412345678", AssertAccepted("04+12345678").Value);
    }

    // ------------------------------------------------------------------ Create: rejected input

    [Theory]
    [InlineData("1234567")]            // 7 characters
    [InlineData("041234567")]          // 9 characters
    [InlineData("04123456789")]        // 11 characters, not a 61 prefix
    [InlineData("0412345678901")]      // 13 characters
    [InlineData("abcdefghij")]         // 10 characters, not digits
    [InlineData("04123A5678")]
    public void Create_WrongLengthOrNonDigits_ReturnsNumberInvalid(string input) =>
        AssertRejected(input, PhoneNumberErrors.NumberInvalid);

    [Theory]
    [InlineData("(02) 9876 5432")]     // only whitespace and '+' are stripped, so punctuation is rejected
    [InlineData("0412-345-678")]
    [InlineData("0412.345.678")]
    [InlineData("0061412345678")]      // 0061 international dialling prefix is not recognised
    [InlineData("+610412345678")]      // trunk zero left in after the country code
    public void Create_UnsupportedAustralianFormats_ReturnsNumberInvalid(string input) =>
        AssertRejected(input, PhoneNumberErrors.NumberInvalid);

    [Theory]
    [InlineData("+64211234567")]       // NZ
    [InlineData("+14155552671")]       // US
    public void Create_NonAustralianNumbers_ReturnsNumberInvalid(string input)
    {
        // Expected to flip if you take the international (libphonenumber) route.
        AssertRejected(input, PhoneNumberErrors.NumberInvalid);
    }

    // The regex allows an optional 0 followed by 2-5, 7 or 8, so other prefixes are rejected.
    [Theory]
    [InlineData("0000000000")]
    [InlineData("1234567890")]
    [InlineData("0112345678")]
    [InlineData("0612345678")]
    [InlineData("0912345678")]
    public void Create_UnallocatedPrefixes_ReturnsNumberInvalid(string input) =>
        AssertRejected(input, PhoneNumberErrors.NumberInvalid);

    [Fact]
    public void Create_ZeroFivePrefix_IsAccepted() =>
        Assert.Equal("0512345678", AssertAccepted("0512345678").Value);

    [Theory]
    [InlineData("1300123456")]
    [InlineData("1800123456")]
    [InlineData("131234")]
    public void Create_ServiceNumbers_ReturnsNumberInvalid(string input)
    {
        // The regex has no 13/18 branch, so these never get through Create. The "13" layout in
        // ToString() can therefore only apply to values that arrive through FromValue.
        AssertRejected(input, PhoneNumberErrors.NumberInvalid);
    }

    [Theory]
    [InlineData("2)91417776")]
    [InlineData("291-417776")]
    public void Create_TenCharactersWithPunctuation_Quirk_IsAccepted(string input)
    {
        // Create strips whitespace and '+' but not ')' or '-', and the regex tolerates them in places,
        // so a 10-character string with one of them can pass and is stored as typed.
        Assert.Equal(input, AssertAccepted(input).Value);
    }

    [Fact]
    public void Create_NonAsciiDigits_Quirk_IsAccepted()
    {
        // \d in the regex is Unicode-aware, so Arabic-Indic digits are accepted after a leading "04".
        const string input = "04\u0660\u0661\u0662\u0663\u0664\u0665\u0666\u0667";

        Assert.Equal(input, AssertAccepted(input).Value);
    }

    // ------------------------------------------------------------------ Equality and Empty

    [Fact]
    public void Empty_HasEmptyValue() =>
        Assert.Equal(string.Empty, PhoneNumber.Empty.Value);

    [Fact]
    public void Create_DifferentInputFormsOfTheSameNumber_AreEqual()
    {
        PhoneNumber national = AssertAccepted("0412 345 678");
        PhoneNumber international = AssertAccepted("+61412345678");

        Assert.True(national == international);
        Assert.True(national.Equals(international));
    }

    [Fact]
    public void Create_DifferentNumbers_AreNotEqual()
    {
        PhoneNumber first = AssertAccepted("0412345678");
        PhoneNumber second = AssertAccepted("0412345679");

        Assert.True(first != second);
    }

    [Fact]
    public void FromValue_EmptyString_EqualsEmpty()
    {
        // Load-bearing: values read back from storage go through FromValue, and entity code
        // (e.g. EnrolmentUser.PendingPhone == PhoneNumber.Empty) relies on value equality.
        Assert.True(PhoneNumber.FromValue(string.Empty) == PhoneNumber.Empty);
    }

    // ------------------------------------------------------------------ FromValue

    [Theory]
    [InlineData("0412345678", "0412345678")]
    [InlineData(" 0412 345 678 ", "0412345678")]
    [InlineData("+61412345678", "61412345678")]     // Quirk: '+' stripped, but 61 -> 0 conversion is NOT applied
    [InlineData("not a number", "notanumber")]      // Quirk: no validation at all
    public void FromValue_StripsWhitespaceAndPlusOnly(string input, string expected) =>
        Assert.Equal(expected, PhoneNumber.FromValue(input).Value);

    // ------------------------------------------------------------------ ToString()

    [Fact]
    public void ToString_Empty_ReturnsEmptyString() =>
        Assert.Equal(string.Empty, PhoneNumber.Empty.ToString());

    [Theory]
    [InlineData("0412345678", "0412 345 678")]
    [InlineData("1300123456", "1300 123 456")]      // "13" prefix uses the mobile layout (only reachable via FromValue)
    [InlineData("0298765432", "(02) 9876 5432")]
    [InlineData("0398765432", "(03) 9876 5432")]
    [InlineData("0798765432", "(07) 9876 5432")]
    [InlineData("0898765432", "(08) 9876 5432")]
    [InlineData("1800123456", "1800123456")]        // any other prefix is left unformatted
    public void ToString_FormatsByPrefix(string value, string expected) =>
        Assert.Equal(expected, PhoneNumber.FromValue(value).ToString());

    [Fact]
    public void ToString_ShortValueFromFromValue_Quirk_Throws()
    {
        // FromValue does not validate, and the formatter indexes into the string without checking length.
        PhoneNumber truncated = PhoneNumber.FromValue("041");

        Assert.Throws<ArgumentOutOfRangeException>(() => truncated.ToString());
    }

    // ------------------------------------------------------------------ ToString(Format)

    [Theory]
    [InlineData(PhoneNumber.Format.Mobile, "0412 345 678")]
    [InlineData(PhoneNumber.Format.LandLine, "(04) 1234 5678")]     // layout is the caller's choice, not checked against the number
    [InlineData(PhoneNumber.Format.International, "61412345678")]   // no leading '+'
    [InlineData(PhoneNumber.Format.None, "0412345678")]
    public void ToString_WithExplicitFormat_AppliesThatLayout(PhoneNumber.Format format, string expected) =>
        Assert.Equal(expected, AssertAccepted("0412345678").ToString(format));

    [Theory]
    [InlineData(PhoneNumber.Format.Mobile)]
    [InlineData(PhoneNumber.Format.LandLine)]
    [InlineData(PhoneNumber.Format.International)]
    public void ToString_EmptyWithExplicitFormat_Quirk_Throws(PhoneNumber.Format format) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PhoneNumber.Empty.ToString(format));

    [Fact]
    public void ToString_EmptyWithNoneFormat_ReturnsEmptyString() =>
        Assert.Equal(string.Empty, PhoneNumber.Empty.ToString(PhoneNumber.Format.None));

    // ------------------------------------------------------------------ IsMobile

    [Theory]
    [InlineData("0412345678", true)]
    [InlineData("0298765432", false)]
    [InlineData("1300123456", false)]
    [InlineData("", false)]
    public void IsMobile_ReflectsZeroFourPrefix(string value, bool expected) =>
        Assert.Equal(expected, PhoneNumber.FromValue(value).IsMobile());

    [Fact]
    public void IsMobile_Empty_IsFalse() =>
        Assert.False(PhoneNumber.Empty.IsMobile());

    // ------------------------------------------------------------------ Serialisation

    [Fact]
    public void Json_RoundTrip_PreservesValue()
    {
        // The [JsonConstructor] exists for a reason; a change to what Value holds changes what is persisted.
        PhoneNumber original = AssertAccepted("0412345678");

        string json = JsonConvert.SerializeObject(original);
        PhoneNumber? restored = JsonConvert.DeserializeObject<PhoneNumber>(json);

        Assert.NotNull(restored);
        Assert.Equal(original.Value, restored!.Value);
    }

    // ------------------------------------------------------------------ Helpers (the only code that touches the Result API)

    private static PhoneNumber AssertAccepted(string input)
    {
        Result<PhoneNumber> result = PhoneNumber.Create(input);

        Assert.True(result.IsSuccess, $"Expected '{input}' to be accepted.");

        return result.Value;
    }

    private static void AssertRejected(string? input, Error expected)
    {
        Result<PhoneNumber> result = PhoneNumber.Create(input);

        Assert.True(result.IsFailure, $"Expected '{input}' to be rejected.");
        Assert.Equal(expected, result.Error);
    }
}