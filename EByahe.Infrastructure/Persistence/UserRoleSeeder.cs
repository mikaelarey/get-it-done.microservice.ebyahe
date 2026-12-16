using Microsoft.EntityFrameworkCore;
using EByahe.Domain.Models;

namespace EByahe.Infrastructure.Persistence;

// These are fixed system roles. Seed IDs, codes and timestamps must not depend on startup time.
internal static class UserRoleSeeder
{
  public static void Configure(ModelBuilder builder)
  {
    var role = builder.Entity<CodeDecodeUserRole>();
    role.ToTable("CodeDecodeUserRoles");
    role.HasKey(x => x.Id);
    role.Property(x => x.Id).ValueGeneratedNever();
    role.Property(x => x.Code).UseIdentityColumn(1, 1);
    role.HasAlternateKey(x => x.Code);
    role.Property(x => x.Decode).HasMaxLength(64).IsUnicode(false).IsRequired();
    role.HasIndex(x => x.Decode).IsUnique();
    role.Property(x => x.CreatedBy).HasMaxLength(255).HasDefaultValue("System").IsRequired();
    role.Property(x => x.DateTimeCreated).HasDefaultValueSql("SYSUTCDATETIME()");
    // The bootstrap lookup's System actor is a literal: linking it back to RefUsers
    // would create a seeding cycle, because RefUsers itself references this table.
    role.HasData(
      new CodeDecodeUserRole { Id = Guid.Parse("97e75b32-691d-4611-a01a-000000000001"), Code = 1, Decode = "Normal", CreatedBy = "System", DateTimeCreated = new DateTimeOffset(2026, 12, 16, 0, 0, 0, TimeSpan.Zero) },
      new CodeDecodeUserRole { Id = Guid.Parse("97e75b32-691d-4611-a01a-000000000002"), Code = 2, Decode = "Administrator", CreatedBy = "System", DateTimeCreated = new DateTimeOffset(2026, 12, 16, 0, 0, 0, TimeSpan.Zero) },
      new CodeDecodeUserRole { Id = Guid.Parse("97e75b32-691d-4611-a01a-000000000003"), Code = 3, Decode = "Partner", CreatedBy = "System", DateTimeCreated = new DateTimeOffset(2026, 12, 16, 0, 0, 0, TimeSpan.Zero) });
    builder.Entity<RefUser>().Ignore(x => x.Role);
    builder.Entity<RefUser>().Property(x => x.CodeDecodeUserRole).HasDefaultValue(1);
    builder.Entity<RefUser>().HasOne(x => x.UserRole).WithMany().HasForeignKey(x => x.CodeDecodeUserRole)
      .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict);
  }
}
