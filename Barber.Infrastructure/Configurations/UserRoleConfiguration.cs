using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barber.Infrastructure.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<int>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<int>> builder)
        {
            builder.HasData(
                // SUPERADMIN (Sercan -> SuperAdmin)
                new IdentityUserRole<int>
                {
                    RoleId = 1,
                    UserId = 1
                },
                // ADMIN ( Berber -> Admin)
                new IdentityUserRole<int>
                {
                    RoleId = 2,
                    UserId = 2
                }
            );
        }
    }
}