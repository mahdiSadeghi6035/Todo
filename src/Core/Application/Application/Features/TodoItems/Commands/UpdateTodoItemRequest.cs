using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.DTOs.TodoItems.Validations;
using MediatR;

namespace Application.Features.TodoItems.Commands;

public class UpdateTodoItemRequest : IRequest<ResponsePattern>
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
}
public class UpdateTodoItemHandler : IRequestHandler<UpdateTodoItemRequest, ResponsePattern>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public UpdateTodoItemHandler(ITodoItemRepository todoItemRepository)
    {
        _todoItemRepository = todoItemRepository;
    }

    public async Task<ResponsePattern> Handle(UpdateTodoItemRequest request, CancellationToken cancellationToken)
    {
        UpdateTodoItemRequestValidation newUpdateTodoItemRequestValidation = new();
        var validationResult = newUpdateTodoItemRequestValidation.Validate(request).ToResult();
        if (!validationResult.IsSuccess)
            return validationResult;

        var todoItem = await _todoItemRepository.GetByIdAsync(request.Id);
        if (todoItem is null)
            return ResponsePattern.Failed(StatusCode.NotFound, new ResponsePatternError(PropertyName.General, "Record not found."));


        todoItem.Update(request.Title, request.Description);
        await _todoItemRepository.SaveChangesAsync();

        return ResponsePattern.Success();
    }
}
