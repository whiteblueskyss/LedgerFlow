using Microsoft.EntityFrameworkCore;
using LedgerFlow.Domain.Entities;

public class AppDbContext : DbContext
{
    public DbSet<FiscalYear> FiscalYears => Set<FiscalYear>();
    public DbSet<ParentAccount> ParentAccounts => Set<ParentAccount>();
    public DbSet<LedgerAccount> LedgerAccounts => Set<LedgerAccount>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionLine> TransactionLines => Set<TransactionLine>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}