using Microsoft.EntityFrameworkCore;

namespace Cashflow.db;
public class CashflowDbContext : DbContext
{
    public CashflowDbContext(DbContextOptions<CashflowDbContext> options)
            : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CashflowDbContext).Assembly);
    }
    public DbSet<User> Users { get; set; }
    public DbSet<FinancialInstitution> FinancialInstitutions { get; set; }
    public DbSet<Operation> Operations { get; set; }
}