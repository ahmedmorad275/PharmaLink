using Microsoft.EntityFrameworkCore;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Infrastructure.Persistence;

public class PharmaLinkDb : DbContext
{
    public PharmaLinkDb(DbContextOptions<PharmaLinkDb> options) : base(options)
    {
    }

    public DbSet<Drug> Drugs => Set<Drug>();
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Drug>().Property(d => d.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Sale>().Property(s => s.Total).HasPrecision(18, 2);
        modelBuilder.Entity<Batch>().Property(i => i.RowVersion).IsRowVersion();
        modelBuilder.Entity<SaleItem>().Property(s => s.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<SaleItem>().Property(s => s.TotalPrice).HasPrecision(18, 2);
        base.OnModelCreating(modelBuilder);
    }
}
