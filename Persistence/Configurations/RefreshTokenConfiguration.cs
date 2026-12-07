using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public  class RefreshTokenConfiguration : BaseEntityConfiguration<RefreshToken>
    {
        public override void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            base.Configure(builder);
            builder.ToTable("RefreshTokens");

            builder.Property(t => t.TokenHash).IsRequired().HasMaxLength(64);

            builder.Property(t => t.ReplacedByTokenHash).HasMaxLength(64);

            builder.Property(t => t.ExpiresAt).IsRequired();

            builder.HasIndex(t => t.TokenHash).IsUnique();

            builder.HasIndex(t => t.UserId);

            builder.HasOne(t => t.User)
                   .WithMany()
                   .HasForeignKey(t => t.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
