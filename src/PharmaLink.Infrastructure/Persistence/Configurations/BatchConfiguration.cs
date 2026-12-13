using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Infrastructure.Persistence.Configurations;

public class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.HasIndex(b => b.BatchNumber).IsUnique();

        builder.Property(b => b.RowVersion).IsRowVersion();

        builder.HasOne(b => b.Drug).WithMany().HasForeignKey(b => b.DrugId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(b => b.Branch).WithMany().HasForeignKey(b => b.BranchId).OnDelete(DeleteBehavior.Cascade);
    }

}
