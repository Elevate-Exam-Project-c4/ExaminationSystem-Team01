using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FullName).IsRequired().HasMaxLength(150);

            builder.Property(u => u.Status)
                   .HasConversion<string>()
                   .HasMaxLength(20)
                   .IsRequired()
                   .HasDefaultValue(AccountStatus.Pending);

            builder.Property(u => u.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            // Case insensitive for duplicate protect in  db
            builder.HasIndex(u => u.NormalizedEmail)
                   .HasDatabaseName("EmailIndex")
                   .IsUnique()
                   .HasFilter("[NormalizedEmail] IS NOT NULL");
        }
    }
}