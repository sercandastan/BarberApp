using Barber.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Barber.Infrastructure.Data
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
            // Identity tablolarının (Users, Roles vb.) oluşması için bu şart
            base.OnModelCreating(builder);

            // Assembly içindeki IEntityTypeConfiguration (CFG) sınıflarını uygular
            // (AppUser_CFG ve AppRole_CFG burada devreye girer)
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // --- MANUEL İLİŞKİ AYARLARI ---

            // AppUser <-> Employee (Birebir İlişki)
            builder.Entity<AppUser>()
                .HasOne(u => u.EmployeeDetails)
                .WithOne(e => e.AppUser)
                .HasForeignKey<Employee>(e => e.AppUserId)
                .IsRequired();

            // Müşteri Randevuları (AppUser -> Appointment)
            builder.Entity<AppUser>()
                .HasMany(u => u.CustomerAppointments)
                .WithOne(a => a.Customer)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Çalışan Randevuları (Employee -> Appointment)
            builder.Entity<Employee>()
                .HasMany(e => e.Appointments)
                .WithOne(a => a.Employee)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Hizmet Randevuları (Service -> Appointment)
            builder.Entity<Service>()
                .HasMany(s => s.Appointments)
                .WithOne(a => a.Service)
                .HasForeignKey(a => a.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}