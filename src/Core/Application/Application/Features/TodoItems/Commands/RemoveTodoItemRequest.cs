using Application.Commons.DTOs;
using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using MediatR;

namespace Application.Features.TodoItems.Commands;

public class RemoveTodoItemRequest : IRequest<ResponsePattern>
{
    public int Id { get; set; }
}
public class RemoveTodoItemHandler : IRequestHandler<RemoveTodoItemRequest, ResponsePattern>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public RemoveTodoItemHandler(ITodoItemRepository todoItemRepository)
    {
        _todoItemRepository = todoItemRepository;
    }

    public async Task<ResponsePattern> Handle(RemoveTodoItemRequest request, CancellationToken cancellationToken)
    {
        IdValidation newIdValidation = new IdValidation();
        var validationResult = newIdValidation.Validate(request.Id).ToResult();
        if (!validationResult.IsSuccess)
            return validationResult;

        var todoItem = await _todoItemRepository.GetByIdAsync(request.Id);
        if (todoItem is null)
            return ResponsePattern.Failed(StatusCode.NotFound, new ResponsePatternError(PropertyName.General, "Record not found."));

        _todoItemRepository.Remove(todoItem);
        await _todoItemRepository.SaveChangesAsync();

        return ResponsePattern.Success();
    }
}
