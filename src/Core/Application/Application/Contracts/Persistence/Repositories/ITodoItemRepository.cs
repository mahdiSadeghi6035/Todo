using Application.Commons.Responses;
using Application.DTOs.TodoItems;
using Domain.Entities.TodoItems;

namespace Application.Contracts.Persistence.Repositories;

public interface ITodoItemRepository
{
    Task AddAsync(TodoItem todoItem);
    Task SaveChangesAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    void Remove(TodoItem todoItem);
    Task<PaginationResponse<ListTodoItemsDto>> GetListAsync(int page, int pageSize);
}
