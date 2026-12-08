namespace Constellation.Application.Tests.Unit.Extensions;

using Constellation.Core.Enums;
using Core.Extensions;

public class GradeExtensionsTests
{

    [Fact]
    public void AsZeroFilledName_ShouldReturnZeroFilledString_WhenProvidedWithGradeWithSingleDigit()
    {
		// Arrange
		var sut = Grade.Y06;

		// Act
		var result = sut.AsZeroFilledName();

		// Assert
		result.Should().Be("Year 06");
	}
}
