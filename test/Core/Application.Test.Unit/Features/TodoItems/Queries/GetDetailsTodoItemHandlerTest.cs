using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.DTOs.TodoItems;
using Application.Features.TodoItems.Queries;
using Domain.Test.Unit.Entities.TodoItems;
using FluentAssertions;
using Moq;

namespace Application.Test.Unit.Features.TodoItems.Queries;

public class GetDetailsTodoItemHandlerTest
{
    private readonly Mock<ITodoItemRepository> _todoItemRepository;
    private readonly GetDetailsTodoItemHandler _getDetailsTodoItemHandler;
    private readonly TodoItemBuilder _todoItemBuilder;
    public GetDetailsTodoItemHandlerTest()
    {
        _todoItemRepository = new Mock<ITodoItemRepository>();
        _getDetailsTodoItemHandler = new GetDetailsTodoItemHandler(_todoItemRepository.Object);
        _todoItemBuilder = new TodoItemBuilder();
    }
    [Fact]
    public async Task Should_ReturnNullIfNotFoundRecord()
    {
        //arrange
        GetDetailsTodoItemRequest request = new();

        //act
        var result = await _getDetailsTodoItemHandler.Handle(request, new());

        //assert
        result.Data.Should().BeNull();
        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(StatusCode.NotFound);
        result.Errors.Should().BeEquivalentTo(new ResponsePatternError[]
        {
            new ResponsePatternError(PropertyName.General, "Record not found.")
        });
    }
    [Fact]
    public async Task Should_ReturnDetails()
    {
        //arrange
        GetDetailsTodoItemRequest request = new()
        {
            Id = 1
        };
        var newTodoItem = _todoItemBuilder.SetId(request.Id).BuildDoneStatus();
        _todoItemRepository.Setup(t => t.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(newTodoItem);

        //act
        var result = await _getDetailsTodoItemHandler.Handle(request, new());

        //assert
        _todoItemRepository.Verify(t => t.GetByIdAsync(It.Is<int>(t => t == request.Id)));

        result.IsSuccess.Should().BeTrue();
        result.StatusCode.Should().Be(StatusCode.OK);
        result.Data.Should().Be(new DetailsTodoItemDto(newTodoItem.Id, newTodoItem.Title, newTodoItem.Description, (int)newTodoItem.Status, "Done"));
    }
}
