using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.Features.TodoItems.Commands;
using Domain.Entities.TodoItems;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.Common.Utilities;
using Moq;
using System.Diagnostics.Metrics;

namespace Application.Test.Unit.Features.TodoItems.Commands;

public class AddTodoItemHandlerTest
{
    private readonly Mock<ITodoItemRepository> _todoItemRepository;
    private readonly AddTodoItemHandler _addTodoItemHandler;
    public AddTodoItemHandlerTest()
    {
        _todoItemRepository = new Mock<ITodoItemRepository>();
        _addTodoItemHandler = new AddTodoItemHandler(_todoItemRepository.Object);
    }
    [Fact]
    public async Task Should_RequiredValidationError()
    {
        //arrange
        AddTodoItemRequest request = new();

        //act
        var result = await _addTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(nameof(request.Title), $"'{nameof(request.Title)}' must not be empty."),
            new ResponsePatternError(nameof(request.Description), $"'{nameof(request.Description)}' must not be empty."),
        });
    }
    [Fact]
    public async Task Should_MaxLengthValidationError()
    {
        //arrange
        AddTodoItemRequest request = new()
        {
            Title = Faker.StringFaker.Alpha(160),
            Description = Faker.StringFaker.Alpha(360)
        };

        //act
        var result = await _addTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(nameof(request.Title), $"The length of '{nameof(request.Title)}' must be 150 characters or fewer. You entered 160 characters."),
            new ResponsePatternError(nameof(request.Description), $"The length of '{nameof(request.Description)}' must be 350 characters or fewer. You entered 360 characters."),
        });
    }
    [Fact]
    public async Task Should_SuccessAddTodoItem()
    {
        //arrange
        AddTodoItemRequest request = new()
        {
            Title = Faker.StringFaker.Alpha(140),
            Description = Faker.StringFaker.Alpha(300)
        };

        //act
        var result = await _addTodoItemHandler.Handle(request, new());

        //assert
        _todoItemRepository.Verify(t => t.AddAsync(It.Is<TodoItem>(t => t.Title == request.Title && t.Description == request.Description)));
        _todoItemRepository.Verify(t => t.SaveChangesAsync());

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);
        result.Errors.Should().BeEmpty();
        result.Data.Should().NotBeNull();
    }
}
