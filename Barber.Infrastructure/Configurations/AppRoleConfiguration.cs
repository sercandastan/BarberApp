using Barber.Domain.Constants;
using Barber.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.ModelConfigurations
{
    public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
    {
        public void Configure(EntityTypeBuilder<AppRole> builder)
        {
            builder.HasData(
                new AppRole
                {
                    Id = 1,
                    Name = RoleConsts.SuperAdmin,
                    NormalizedName = RoleConsts.SuperAdmin.ToUpper(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    Description = "Super Administrator with full permissions"
                },
                new AppRole
                {
                    Id = 2,
                    Name = RoleConsts.Admin,
                    NormalizedName = RoleConsts.Admin.ToUpper(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    Description = "Administrator with limited permissions"
                },
                new AppRole
                {
                    Id =3,
                    Name = RoleConsts.Employee,
                    NormalizedName =RoleConsts.Employee.ToUpper(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    Description = "Employee Role"
                },
                new AppRole
                {
                    Id =4,
                    Name = RoleConsts.Customer,
                    NormalizedName = RoleConsts.Customer.ToUpper(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    Description = "Customer Role"
                });
        }
    }
}
