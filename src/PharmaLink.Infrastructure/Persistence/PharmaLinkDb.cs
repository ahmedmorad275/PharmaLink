using Microsoft.EntityFrameworkCore;
using PharmaLink.Domain.Entities;
using PharmaLink.Infrastructure.Persistence.Configurations;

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
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserCofiguration).Assembly);
    }
}
