using Barber.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barber.Infrastructure.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            // Hizmet tablosuna varsayılan verileri ekleyelim
            builder.HasData(
                new Service
                {
                    Id = 1,
                    ServiceName = "Saç Kesimi",
                    Description = "Klasik saç kesimi ve yıkama",
                    Price = 200,
                    Duration = TimeSpan.FromMinutes(30), // 30 Dakika
                    IsActive = true
                },
                new Service
                {
                    Id = 2,
                    ServiceName = "Sakal Tıraşı",
                    Description = "Sıcak havlu ile sakal tıraşı",
                    Price = 100,
                    Duration = TimeSpan.FromMinutes(15), // 15 Dakika
                    IsActive = true
                },
                new Service
                {
                    Id = 3,
                    ServiceName = "Saç + Sakal (Full)",
                    Description = "Tam bakım paketi",
                    Price = 250,
                    Duration = TimeSpan.FromMinutes(45), // 45 Dakika
                    IsActive = true
                }
            );
        }
    }
}