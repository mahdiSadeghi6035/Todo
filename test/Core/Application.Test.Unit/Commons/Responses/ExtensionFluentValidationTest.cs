using Application.Commons.Responses;
using FluentAssertions;
using FluentValidation.Results;

namespace Application.Test.Unit.Commons.Responses;

public class ExtensionFluentValidationTest
{
    [Fact]
    public void Should_SuccessValidation()
    {
        //arrange
        ValidationResult newValidationResult = new();

        //act
        var result = newValidationResult.ToResult();

        //assert
        result.StatusCode.Should().Be(StatusCode.OK);
        result.IsSuccess.Should().BeTrue();
        result.Errors.Should().BeEmpty();
        result.Data.Should().BeNull();
    }
    [InlineData("Name", "Name has required.")]
    [InlineData("Age", "Age has required.")]
    [Theory]
    public void Should_FailValidation(string propertyName, string errorMessage)
    {
        //arrange
        ValidationResult newValidationResult = new()
        {
            Errors = new List<ValidationFailure>()
            {
                new ValidationFailure(propertyName, errorMessage),
            }
        };

        //act
        var result = newValidationResult.ToResult();

        //assert
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().ContainEquivalentOf(new ResponsePatternError(propertyName, errorMessage));
    }
}
