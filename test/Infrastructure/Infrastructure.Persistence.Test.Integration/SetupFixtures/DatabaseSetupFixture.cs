using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Test.Integration.SetupFixtures;

public class DatabaseSetupFixture : IDisposable
{
    private readonly string _connectionString = "Server=localhost,8005;Database=tododb;User Id=sa;Password=Aa13846035;Encrypt=False";
    public TodoDbContext DbContext { get; set; }
    private readonly IDbContextTransaction _transaction;
    public DatabaseSetupFixture()
    {
        var dbContextBuilder = new DbContextOptionsBuilder<TodoDbContext>().UseSqlServer(_connectionString);
        DbContext = new TodoDbContext(dbContextBuilder.Options);

        _transaction = DbContext.Database.BeginTransaction();
    }
    public void Dispose()
    {
        _transaction.Rollback();
        _transaction.Dispose();
        DbContext.Dispose();
    }
}
 