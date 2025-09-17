namespace Domain.Entities.TodoItems;

public sealed class TodoItem
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public TodoItemStatus Status { get; set; }

    public TodoItem(string? title, string? description)
    {
        Title = title;
        Description = description;
        Status = TodoItemStatus.InProgress;
    }
    public void Update(string? title, string description)
    {
        Title = title;
        Description = description;
    }
    public void DoneTask()
    {
        Status = TodoItemStatus.Done;
    }
}
