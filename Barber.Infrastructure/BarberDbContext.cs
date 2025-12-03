using Barber.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.AppConfig;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure
{
    public class BarberDbContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public BarberDbContext(DbContextOptions<BarberDbContext> options) : base(options)
        {
        }

        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Service> Services { get; set; }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            //AppUser <-> Employee Birebir ilişkisi
            builder.Entity<AppUser>()
                .HasOne(u => u.EmployeeDetails)
                .WithOne(e => e.AppUser)
                .HasForeignKey<Employee>(e => e.AppUserId)
                .IsRequired();

            //Müşteri Randevuları (AppUser -> CustomerAppointments)
            builder.Entity<AppUser>()
                .HasMany(u => u.CustomerAppointments)
                .WithOne(a => a.Customer)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);


            // Employee -> Appointment (Çalışan Randevuları İlişkisi)
            builder.Entity<Employee>()
                .HasMany(e => e.Appointments)
                .WithOne(a => a.Employee)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);


            // Service -> Appointment
            builder.Entity<Service>()
                .HasMany(s => s.Appointments)
                .WithOne(a => a.Service)
                .HasForeignKey(a=> a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            builder.Entity<IdentityUserRole<int>>().HasData(
                new IdentityUserRole<int> { UserId = 1, RoleId = 1 });
            builder.Entity<IdentityUserRole<int>>().HasData(
    new IdentityUserRole<int> { UserId = 2, RoleId = 2 });

        }



    }

    

}
