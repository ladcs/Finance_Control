using Microsoft.EntityFrameworkCore;

namespace Cashflow.Infrastructure.Persistence;
public class CashflowDbContext : DbContext
{
    public CashflowDbContext(DbContextOptions<CashflowDbContext> options)
            : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<FinancialInstitution> FinancialInstitutions { get; set; }
    public DbSet<Operation> Operations { get; set; }
}