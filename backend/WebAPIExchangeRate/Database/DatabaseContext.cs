using Microsoft.EntityFrameworkCore;
using WebAPIExchangeRate.Entities;

namespace WebAPIExchangeRate.Database;

public class DatabaseContext : DbContext
{
    public DbSet<Currency> Currencies { get; set; }
    
    public DatabaseContext (DbContextOptions<DatabaseContext> options) : base(options)
    {
        
    }
}
