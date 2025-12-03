using Barber.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.ModelConfigurations
{
    public class AppUser_CFG : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.Property(x => x.FirstName).HasMaxLength(30).HasColumnType("varchar").IsRequired();
            builder.Property(x => x.LastName).HasMaxLength(30).HasColumnType("varchar").IsRequired();



            AppUser admin = new()
            {
                Id = 1,
                FirstName = "Sercan",
                LastName = "Daştan",
                UserName = "srcndstn",
                NormalizedUserName = "SRCNDSTN",
                Email = "srcndstn@mail.com",
                NormalizedEmail = "SRCNDSTN@MAIL.COM",
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                EmailConfirmed = false,


            };

            AppUser customer = new() {
                Id =2,
                FirstName = "Serkan",
                LastName = "Daştan",
                UserName = "serkan",
                NormalizedUserName = "SERKAN",
                Email = "serkan@mail.com",
                NormalizedEmail = "SERKAN@MAIL.COM",
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                EmailConfirmed = false,
            };

            admin.PasswordHash = new PasswordHasher<AppUser>().HashPassword(admin, "Sercan.123");

            customer.PasswordHash = new PasswordHasher<AppUser>().HashPassword(customer, "Serkan.123");

            builder.HasData(admin, customer);
            
        }
    }
}
