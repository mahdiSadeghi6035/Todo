using Application.Contracts.Persistence.Repositories;
using Application.Features.TodoItems.Queries;
using Domain.Test.Unit.Entities.TodoItems;
using Moq;

namespace Application.Test.Unit.Features.TodoItems.Queries;

public class GetListTodoItemsHandlerTest
{
    private readonly Mock<ITodoItemRepository> _todoItemRepository;
    private readonly GetListTodoItemsHandler _getListTodoItemsHandler;
    private readonly TodoItemBuilder _todoItemBuilder;
    public GetListTodoItemsHandlerTest()
    {
        _todoItemRepository = new Mock<ITodoItemRepository>();
        _getListTodoItemsHandler = new GetListTodoItemsHandler(_todoItemRepository.Object);
        _todoItemBuilder = new TodoItemBuilder();
    }
    [Fact]
    public async Task Should_ReturnListTodoItems()
    {
        //arrange
        GetListTodoItemsRequest request = new() { Page = 1, PageSize = 10 };

        //act
        var result = await _getListTodoItemsHandler.Handle(request, new());

        //assert
        _todoItemRepository.Verify(t => t.GetListAsync(It.Is<int>(t => t == request.Page), It.Is<int>(t => t == request.PageSize)));
    }
}
