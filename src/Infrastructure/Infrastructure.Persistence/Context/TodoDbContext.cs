using Domain.Entities.TodoItems;
using Infrastructure.Persistence.Configures;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Context;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var assembly = typeof(TodoItemConfigure).Assembly;
        modelBuilder.ApplyConfigurationsFromAssembly(assembly);

        base.OnModelCreating(modelBuilder);
    }
    public DbSet<TodoItem> TodoItems { get; set; }
}
