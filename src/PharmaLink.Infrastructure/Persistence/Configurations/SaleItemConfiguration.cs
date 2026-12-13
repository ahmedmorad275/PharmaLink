using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Infrastructure.Persistence.Configurations;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.Property(s => s.UnitPrice).HasPrecision(18, 2);

        builder.Property(s => s.TotalPrice).HasPrecision(18, 2);

        builder.HasOne(s => s.Sale).WithMany(o => o.Items).HasForeignKey(s => s.SaleId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Batch).WithMany().HasForeignKey(s => s.BatchId).OnDelete(DeleteBehavior.Restrict);
    }
}
