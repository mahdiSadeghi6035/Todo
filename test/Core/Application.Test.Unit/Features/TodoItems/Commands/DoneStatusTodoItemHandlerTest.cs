using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.Features.TodoItems.Commands;
using Domain.Entities.TodoItems;
using Domain.Test.Unit.Entities.TodoItems;
using FluentAssertions;
using Moq;

namespace Application.Test.Unit.Features.TodoItems.Commands;

public class DoneStatusTodoItemHandlerTest
{
    private readonly Mock<ITodoItemRepository> _todoItemRepository;
    private readonly DoneStatusTodoItemHandler _doneStatusTodoItemHandler;
    private readonly TodoItemBuilder _todoItemBuilder;
    public DoneStatusTodoItemHandlerTest()
    {
        _todoItemRepository = new Mock<ITodoItemRepository>();
        _doneStatusTodoItemHandler = new DoneStatusTodoItemHandler(_todoItemRepository.Object);
        _todoItemBuilder = new TodoItemBuilder();
    }
    [Fact]
    public async Task Should_RequiredValidationError()
    {
        //arrange
        DoneStatusTodoItemRequest request = new();

        //act
        var result = await _doneStatusTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.UnprocessableEntity);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(nameof(request.Id), $"'{nameof(request.Id)}' must not be empty."),
        });
    }
    [Fact]
    public async Task Should_NotFoundRecordError()
    {
        //arrange
        DoneStatusTodoItemRequest request = new()
        {
            Id = 1,
        };

        //act
        var result = await _doneStatusTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_NotChangeStatus_WhenAlreadyDone()
    {
        //arrange
        DoneStatusTodoItemRequest request = new()
        {
            Id = 1,
        };
        var newTodoItem = _todoItemBuilder.SetId(request.Id).BuildDoneStatus();
        _todoItemRepository.Setup(t => t.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(newTodoItem);

        //act
        var result = await _doneStatusTodoItemHandler.Handle(request, new());

        //assert

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.BadRequest);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Task is already marked as done.")
        });
    }

    [Fact]
    public async Task Should_SuccessDoneStatusTodoItem()
    {
        //arrange
        DoneStatusTodoItemRequest request = new()
        {
            Id = 1,
        };
        var newTodoItem = _todoItemBuilder.SetId(request.Id).Build();
        _todoItemRepository.Setup(t => t.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(newTodoItem);

        //act
        var result = await _doneStatusTodoItemHandler.Handle(request, new());

        //assert
        _todoItemRepository.Verify(t => t.GetByIdAsync(It.Is<int>(t => t == request.Id)));
        _todoItemRepository.Verify(t => t.SaveChangesAsync());

        newTodoItem.Status.Should().Be(TodoItemStatus.Done);

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);
    }
}
