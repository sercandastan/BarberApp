using Barber.Domain.Entities;
using Barber.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Barber.Infrastructure.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            // AppUserId ile ilişkiyi belirtiyoruz
            builder.HasOne(e => e.AppUser)
                   .WithMany()
                   .HasForeignKey(e => e.AppUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Varsayılan Çalışan Verisi
            builder.HasData(
                new Employee
                {
                    Id = 1,
                    AppUserId = 2, // Veritabanındaki "Ahmet Admin" kullanıcısı
                    FullName = "İsmail Berber",
                    Title = "Kıdemli Kuaför",
                    Bio = "Saç kesim uzmanı.",
                    PhotoUrl = "default.jpg",
                    IsBookable = true,
                    CreatedAt = DateTime.Now,
                    Status = Status.Active,
                    WorkScheduleJson = "[{\"Day\":1,\"Start\":\"09:00\",\"End\":\"18:00\"},{\"Day\":2,\"Start\":\"09:00\",\"End\":\"18:00\"}]"

                }
            );
        }
    }
}