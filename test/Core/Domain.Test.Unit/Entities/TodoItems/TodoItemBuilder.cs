using Domain.Entities.TodoItems;

namespace Domain.Test.Unit.Entities.TodoItems;

public class TodoItemBuilder
{
    int? _id;
    string _title = "title";
    string _description = "description";

    public TodoItem Build() => new TodoItem(_title, _description) { Id = _id.HasValue ? _id.Value : 0, };
    public TodoItem BuildDoneStatus() => new TodoItem(_title, _description) { Id = _id.HasValue ? _id.Value : 0, Status = TodoItemStatus.Done };

    public TodoItemBuilder SetId(int id)
    {
        _id = id;
        return this;
    }

    public TodoItemBuilder SetTitle(string title)
    {
        _title = title;
        return this;
    }

    public TodoItemBuilder SeDescription(string description)
    {
        _description = description;
        return this;
    }


}
