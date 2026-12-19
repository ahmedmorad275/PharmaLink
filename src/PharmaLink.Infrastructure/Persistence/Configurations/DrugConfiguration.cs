using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Infrastructure.Persistence.Configurations;

public class DrugConfiguration : IEntityTypeConfiguration<Drug>
{
  public void Configure(EntityTypeBuilder<Drug> builder)
  {
    builder.HasIndex(d => d.TradeName).IsUnique().HasFilter("[IsDeleted] = 0");

    builder.HasIndex(d => d.GenericName);

    builder.HasQueryFilter(d => !d.IsDeleted);

    builder.Property(d => d.Price).HasPrecision(18, 2);

    builder.Property(d => d.TradeName).HasMaxLength(250);
    builder.Property(d => d.GenericName).HasMaxLength(250);
    builder.Property(d => d.CompanyName).HasMaxLength(250);
  }
}
