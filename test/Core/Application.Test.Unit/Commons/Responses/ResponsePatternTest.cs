using Application.Commons.Responses;
using FluentAssertions;

namespace Application.Test.Unit.Commons.Responses;

public class ResponsePatternTest
{
    [Fact]
    public void Should_SuccessOperation()
    {

        //act
        var result = ResponsePattern.Success();

        //assert
        result.StatusCode.Should().Be(StatusCode.OK);
        result.IsSuccess.Should().BeTrue();
        result.Errors.Should().BeEmpty();
        result.Data.Should().BeNull();
    }
    [Fact]
    public void Should_SuccessSetDataOperation()
    {
        //arrange
        IdResponse<int> newIdResponse = new IdResponse<int>()
        {
            Id = 50,
        };

        //act
        var result = ResponsePattern.Success(newIdResponse);

        //assert
        result.StatusCode.Should().Be(StatusCode.OK);
        result.IsSuccess.Should().BeTrue();
        result.Errors.Should().BeEmpty();
        result.Data.Should().Be(newIdResponse);
    }

    [Fact]
    public void Should_FailedOperation()
    {
        //arrange
        ResponsePatternError[] responsePatternErrors = new ResponsePatternError[]
        {
            new ResponsePatternError("Name","Name has required."),
            new ResponsePatternError("Age","Age has required.")
        };
        int statusCode = StatusCode.UnprocessableEntity;

        //act
        var result = ResponsePattern.Failed(statusCode, responsePatternErrors);

        //assert
        result.StatusCode.Should().Be(statusCode);
        result.IsSuccess.Should().BeFalse();
        result.Errors.Should().BeEquivalentTo(responsePatternErrors);
        result.Data.Should().BeNull();
    }
}
