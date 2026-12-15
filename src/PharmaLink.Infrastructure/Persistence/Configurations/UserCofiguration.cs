using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Infrastructure.Persistence.Configurations;

public class UserCofiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.HasIndex(u => u.UserName).IsUnique();
    builder.Property(u => u.UserName).HasMaxLength(50);

    builder.Property(u => u.Role).HasConversion<string>();

    builder.Property(u => u.IsActive).HasConversion<string>();

    builder.HasOne(u => u.Branch)
        .WithMany()
        .HasForeignKey(u => u.BranchId);
  }
}
