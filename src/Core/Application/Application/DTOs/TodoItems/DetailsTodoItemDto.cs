namespace Application.DTOs.TodoItems;

public record DetailsTodoItemDto(int Id, string Title, string Description, int Status, string StatusTitle);