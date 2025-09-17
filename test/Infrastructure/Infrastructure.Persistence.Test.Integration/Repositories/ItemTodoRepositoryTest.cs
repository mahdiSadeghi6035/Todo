using Application.Commons.Features;
using Application.DTOs.TodoItems;
using Domain.Entities.TodoItems;
using Domain.Test.Unit.Entities.TodoItems;
using FluentAssertions;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Persistence.Test.Integration.SetupFixtures;

namespace Infrastructure.Persistence.Test.Integration.Repositories;

public class ItemTodoRepositoryTest : IClassFixture<DatabaseSetupFixture>
{
    private readonly DatabaseSetupFixture _databaseSetupFixture;
    private readonly TodoItemBuilder _todoItemBuilder;
    private readonly TodoItemRepository _todoItemRepository;
    public ItemTodoRepositoryTest(DatabaseSetupFixture databaseSetupFixture)
    {
        _databaseSetupFixture = databaseSetupFixture;
        _todoItemRepository = new TodoItemRepository(databaseSetupFixture.DbContext);
        _todoItemBuilder = new TodoItemBuilder();
    }
    private async Task<TodoItem> AddAsync(TodoItem todoItem)
    {

        await _todoItemRepository.AddAsync(todoItem);
        await _todoItemRepository.SaveChangesAsync();

        return todoItem;

    }
    [Fact]
    public async Task Should_AddNewItemTodo()
    {
        //arrange
        var newTodoItem = _todoItemBuilder.Build();

        //act
        await _todoItemRepository.AddAsync(newTodoItem);
        await _todoItemRepository.SaveChangesAsync();

        //assert
        newTodoItem.Id.Should().BeGreaterThan(0);
    }
    [Fact]
    public async Task Should_GetDetailsTodoItem()
    {
        //arrange
        var todoItem = _todoItemBuilder.Build();

        var newTodoItem = await AddAsync(todoItem);

        //act
        var result = await _todoItemRepository.GetByIdAsync(newTodoItem.Id);

        //assert
        result.Should().BeEquivalentTo(newTodoItem);
    }
    [Fact]
    public async Task Should_GetDetailsTodoItemReturnNullIfNotFoundRecord()
    {
        //arrange
        int id = 0;

        //act
        var result = await _todoItemRepository.GetByIdAsync(id);

        //assert
        result.Should().BeNull();
    }
    [Fact]
    public async Task Should_RemoveTodoItem()
    {
        //arrange
        var todoItem = _todoItemBuilder.Build();
        var newTodoItem = await AddAsync(todoItem);

        //act
        _todoItemRepository.Remove(newTodoItem);
        await _todoItemRepository.SaveChangesAsync();

        var getTodoItem = await _todoItemRepository.GetByIdAsync(newTodoItem.Id);

        //assert
        getTodoItem.Should().BeNull();
    }
    [Fact]
    public async Task Should_GetListTodo()
    {
        //arrange
        string description = Faker.StringFaker.Alpha(50);
        var todoItem = _todoItemBuilder.SeDescription(description).Build();
        var newTodoItem = await AddAsync(todoItem);


        int page = 1;
        int pageSize = 10;

        //act
        var result = await _todoItemRepository.GetListAsync(page, pageSize);

        //assert
        result.Data.Should().AllBeOfType<ListTodoItemsDto>();
        result.Data.Should().HaveCountLessThanOrEqualTo(pageSize);
        result.Data.Should().ContainEquivalentOf(new ListTodoItemsDto(newTodoItem.Id, newTodoItem.Title, 
            newTodoItem.Description.CutDescription(),
            "In Progress"));
    }
}
