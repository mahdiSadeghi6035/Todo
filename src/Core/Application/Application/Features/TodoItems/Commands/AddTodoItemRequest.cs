using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.DTOs.TodoItems.Validations;
using Domain.Entities.TodoItems;
using MediatR;

namespace Application.Features.TodoItems.Commands;

public class AddTodoItemRequest : IRequest<ResponsePattern>
{
    public string? Title { get; set; }
    public string? Description { get; set; }
}
public class AddTodoItemHandler : IRequestHandler<AddTodoItemRequest, ResponsePattern>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public AddTodoItemHandler(ITodoItemRepository todoItemRepository)
    {
        _todoItemRepository = todoItemRepository;
    }

    public async Task<ResponsePattern> Handle(AddTodoItemRequest request, CancellationToken cancellationToken)
    {
        AddTodoItemRequestValidation newAddTodoItemRequestValidation = new();
        var validationResult = newAddTodoItemRequestValidation.Validate(request).ToResult();
        if (!validationResult.IsSuccess)
            return validationResult;

        TodoItem newTodoItem = new(request.Title, request.Description);

        await _todoItemRepository.AddAsync(newTodoItem);
        await _todoItemRepository.SaveChangesAsync();

        IdResponse<int> idResponse = new IdResponse<int>()
        {
            Id = newTodoItem.Id,
        };

        return ResponsePattern.Success(idResponse);

    }
}
