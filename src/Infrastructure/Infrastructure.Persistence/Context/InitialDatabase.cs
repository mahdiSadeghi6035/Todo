using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Context;

internal class InitialDatabase(DbContext? dbContext)
{
    private DbContext _dbContext { get; set; } = dbContext;


    public void Initial() => _dbContext.Database.Migrate();

}
