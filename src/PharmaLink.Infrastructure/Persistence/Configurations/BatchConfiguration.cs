using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaLink.Domain.Entities;
namespace PharmaLink.Infrastructure.Persistence.Configurations;

public class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.HasIndex(b => new { b.BatchNumber, b.DrugId, b.BranchId }).IsUnique();

        builder.Property(b => b.BatchNumber).HasMaxLength(250);

        builder.Property(b => b.RowVersion).IsRowVersion();

        builder.HasQueryFilter(b => !b.Drug.IsDeleted);

        builder.HasOne(b => b.Drug).WithMany(d => d.Batches).HasForeignKey(b => b.DrugId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Branch).WithMany(o => o.Batches).HasForeignKey(b => b.BranchId).OnDelete(DeleteBehavior.Restrict);
    }

}