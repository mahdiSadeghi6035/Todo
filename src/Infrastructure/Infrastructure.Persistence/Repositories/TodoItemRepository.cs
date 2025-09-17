using Application.Commons.Features;
using Application.Commons.Responses;
using Application.Contracts.Persistence.Repositories;
using Application.DTOs.TodoItems;
using Domain.Entities.TodoItems;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TodoItemRepository : ITodoItemRepository
{
    private readonly TodoDbContext _dbContext;

    public TodoItemRepository(TodoDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task AddAsync(TodoItem todoItem) => await _dbContext.TodoItems.AddAsync(todoItem);
    public async Task SaveChangesAsync() => await _dbContext.SaveChangesAsync();
    public async Task<TodoItem?> GetByIdAsync(int id) => await _dbContext.TodoItems.SingleOrDefaultAsync(t => t.Id == id);
    public void Remove(TodoItem todoItem) => _dbContext.TodoItems.Remove(todoItem);
    public async Task<PaginationResponse<ListTodoItemsDto>> GetListAsync(int page, int pageSize)
    {
        var todoItems = await _dbContext.TodoItems
            .OrderByDescending(t => t.Id)
             .Skip((page - 1) * pageSize)
             .Take(pageSize)
            .Select(t => new ListTodoItemsDto(t.Id, t.Title,
            t.Description.CutDescription(), t.Status == TodoItemStatus.Done ? "Done" : "In Progress"))
           .ToListAsync();

        var count = await _dbContext.TodoItems.CountAsync();

        int totalPage = (int)Math.Ceiling((decimal)count / pageSize);
        return new PaginationResponse<ListTodoItemsDto>()
        {
            Data = todoItems,
            TotalPage = totalPage
        };
    }
}
