using exam_system.Common.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole<Guid>>
    {
        public static readonly Guid AdminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public static readonly Guid StudentRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        public void Configure(EntityTypeBuilder<IdentityRole<Guid>> builder)
        {
            builder.HasData(
                new IdentityRole<Guid>
                {
                    Id = AdminRoleId,
                    Name = AppRoles.Admin,
                    NormalizedName = AppRoles.Admin.ToUpperInvariant(),
                    ConcurrencyStamp = "a1b2c3d4-0000-0000-0000-000000000001"
                },
                new IdentityRole<Guid>
                {
                    Id = StudentRoleId,
                    Name = AppRoles.Student,
                    NormalizedName = AppRoles.Student.ToUpperInvariant(),
                    ConcurrencyStamp = "a1b2c3d4-0000-0000-0000-000000000002"
                });
        }
    }
}