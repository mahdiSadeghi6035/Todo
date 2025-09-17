using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.DTOs.TodoItems;
using Domain.Entities.TodoItems;
using MediatR;

namespace Application.Features.TodoItems.Queries;

public class GetDetailsTodoItemRequest : IRequest<ResponsePattern?>
{
    public int Id { get; set; }
}
public class GetDetailsTodoItemHandler : IRequestHandler<GetDetailsTodoItemRequest, ResponsePattern?>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public GetDetailsTodoItemHandler(ITodoItemRepository todoItemRepository)
    {
        _todoItemRepository = todoItemRepository;
    }

    public async Task<ResponsePattern?> Handle(GetDetailsTodoItemRequest request, CancellationToken cancellationToken)
    {
        var todoItem = await _todoItemRepository.GetByIdAsync(request.Id);
        if (todoItem is null)
            return ResponsePattern.Failed(StatusCode.NotFound, new ResponsePatternError(PropertyName.General, "Record not found."));

        string? statusTitle = (todoItem.Status == TodoItemStatus.Done ? "Done" : "In Progress");
        var data = new DetailsTodoItemDto(todoItem.Id, todoItem.Title, todoItem.Description, (int)todoItem.Status, statusTitle);
        return ResponsePattern.Success(data);
    }
}
