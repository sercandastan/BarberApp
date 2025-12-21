using Barber.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Configurations
{
    public class AdminUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            //SUPERADMİN KULLANICI VERİLERİ
            var superAdmin = new AppUser
            {
                Id = 1,
                FirstName = "Super",
                LastName = "Admin",
                UserName = "superadmin",
                NormalizedUserName = "SUPERADMIN",
                Email = "superadmin@mail.com",
                NormalizedEmail = "SUPERADMIN@MAIL.COM",
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                EmailConfirmed = true,

            };
            superAdmin.PasswordHash = new PasswordHasher<AppUser>().HashPassword(superAdmin, "SuperAdmin.123");



            //NORMAL ADMİN KULLANICI VERİLERİ
            var admin = new AppUser
            {
                
                Id = 2,
                FirstName = "Normal",
                LastName = "Admin",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@mail.com",
                NormalizedEmail = "ADMIN@MAIL.COM",
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                EmailConfirmed = true,
            };
            admin.PasswordHash = new PasswordHasher<AppUser>().HashPassword(admin, "Admin.123");


            builder.HasData(superAdmin, admin);


        }
    }
}
