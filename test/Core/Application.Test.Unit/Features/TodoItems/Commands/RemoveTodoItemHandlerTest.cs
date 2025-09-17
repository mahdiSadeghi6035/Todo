using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.Features.TodoItems.Commands;
using Domain.Entities.TodoItems;
using Domain.Test.Unit.Entities.TodoItems;
using FluentAssertions;
using Moq;

namespace Application.Test.Unit.Features.TodoItems.Commands;

public class RemoveTodoItemHandlerTest
{
    private readonly Mock<ITodoItemRepository> _todoItemRepository;
    private readonly RemoveTodoItemHandler _removeTodoItemHandler;
    private readonly TodoItemBuilder _todoItemBuilder;
    public RemoveTodoItemHandlerTest()
    {
        _todoItemRepository = new Mock<ITodoItemRepository>();
        _removeTodoItemHandler = new RemoveTodoItemHandler(_todoItemRepository.Object);
        _todoItemBuilder = new TodoItemBuilder();
    }
    [Fact]
    public async Task Should_RequiredValidationError()
    {
        //arrange
        RemoveTodoItemRequest request = new();

        //act
        var result = await _removeTodoItemHandler.Handle(request, new());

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
        RemoveTodoItemRequest request = new()
        {
            Id = 1,
        };

        //act
        var result = await _removeTodoItemHandler.Handle(request, new());

        //assert
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_SuccessRemoveTodoItem()
    {
        //arrange
        RemoveTodoItemRequest request = new()
        {
            Id = 1,
        };
        var newTodoItem = _todoItemBuilder.SetId(request.Id).Build();
        _todoItemRepository.Setup(t => t.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(newTodoItem);

        //act
        var result = await _removeTodoItemHandler.Handle(request, new());

        //assert
        _todoItemRepository.Verify(t => t.GetByIdAsync(It.Is<int>(t => t == request.Id)));
        _todoItemRepository.Verify(t => t.Remove(It.IsAny<TodoItem>()));
        _todoItemRepository.Verify(t => t.SaveChangesAsync());


        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);
    }
}
