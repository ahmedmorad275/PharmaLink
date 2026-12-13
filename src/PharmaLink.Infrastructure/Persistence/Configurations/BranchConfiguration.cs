using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Infrastructure.Persistence.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.HasIndex(b => b.Name).IsUnique();

        builder.Property(b => b.Name).HasMaxLength(250);

        builder.HasQueryFilter(b => b.IsActive);
    }
}
