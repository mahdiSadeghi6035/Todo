using Domain.Entities.TodoItems;
using FluentAssertions;

namespace Domain.Test.Unit.Entities.TodoItems;

public class TodoItemTest
{
    private readonly TodoItemBuilder _todoItemBuilder;
    public TodoItemTest()
    {
        _todoItemBuilder = new TodoItemBuilder();
    }
    [Fact]
    public void Should_SetValueConstructure()
    {
        //arrange
        string title = "title";
        string description = "description";

        //act
        TodoItem result = new TodoItem(title, description);

        //assert
        result.Title.Should().Be(title);
        result.Description.Should().Be(description);
        result.Status.Should().Be(TodoItemStatus.InProgress);
    }
    [Fact]
    public void Should_SetValueEdit()
    {
        //arrange
        var todoItem = _todoItemBuilder.Build();
        string? title = "new title";
        string? description = "new desc";

        //act
        todoItem.Update(title, description);

        //assert
        todoItem.Title.Should().Be(title);
        todoItem.Description.Should().Be(description);
    }
    [Fact]
    public void Should_SetValueDoneTask()
    {
        //arrange
        var todoItem = _todoItemBuilder.Build();

        //act
        todoItem.DoneTask();

        //assert
        todoItem.Status.Should().Be(TodoItemStatus.Done);
    }
}
