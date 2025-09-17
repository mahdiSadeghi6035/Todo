using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.DTOs.TodoItems;
using MediatR;

namespace Application.Features.TodoItems.Queries;

public class GetListTodoItemsRequest : IRequest<PaginationResponse<ListTodoItemsDto>>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
}
public class GetListTodoItemsHandler : IRequestHandler<GetListTodoItemsRequest, PaginationResponse<ListTodoItemsDto>>
{
    private readonly ITodoItemRepository _todoItemRepository;

    public GetListTodoItemsHandler(ITodoItemRepository todoItemRepository)
    {
        _todoItemRepository = todoItemRepository;
    }

    public async Task<PaginationResponse<ListTodoItemsDto>> Handle(GetListTodoItemsRequest request, CancellationToken cancellationToken)
    {
        return await _todoItemRepository.GetListAsync(request.Page, request.PageSize);
    }
}
