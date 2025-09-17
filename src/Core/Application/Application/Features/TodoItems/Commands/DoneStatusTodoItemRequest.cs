using Application.Commons.DTOs;
using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Domain.Entities.TodoItems;
using MediatR;

namespace Application.Features.TodoItems.Commands;

public class DoneStatusTodoItemRequest : IRequest<ResponsePattern>
{
    public int Id { get; set; }
}
public class DoneStatusTodoItemHandler : IRequestHandler<DoneStatusTodoItemRequest, ResponsePattern>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public DoneStatusTodoItemHandler(ITodoItemRepository todoItemRepository)
    {
        _todoItemRepository = todoItemRepository;
    }

    public async Task<ResponsePattern> Handle(DoneStatusTodoItemRequest request, CancellationToken cancellationToken)
    {
        IdValidation newIdValidation = new();
        var validationResult = newIdValidation.Validate(request.Id).ToResult();
        if (!validationResult.IsSuccess)
            return validationResult;

        var todoItem = await _todoItemRepository.GetByIdAsync(request.Id);
        if (todoItem is null)
            return ResponsePattern.Failed(StatusCode.NotFound, new ResponsePatternError(PropertyName.General, "Record not found."));

        if (todoItem.Status == TodoItemStatus.Done)
            return ResponsePattern.Failed(StatusCode.BadRequest, new ResponsePatternError(PropertyName.General, "Task is already marked as done."));

        todoItem.DoneTask();
        await _todoItemRepository.SaveChangesAsync();


        return ResponsePattern.Success();
    }
}
