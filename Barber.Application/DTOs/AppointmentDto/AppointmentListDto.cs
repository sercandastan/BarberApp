using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.AppointmentDto
{
    public class AppointmentListDto
    {
        // 1. Randevunun Kendi Kimliği
        public int Id { get; set; }

        // 2. Zaman Bilgileri
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        // 3. Durum (Onaylandı, İptal, vs.)
        public string Status { get; set; } // Ekranda "0" veya "1" yerine "Onaylandı" yazması için string tutuyoruz.
        // Mapper'da bunu Enum'dan string'e çevireceğiz.

        // 4. Müşteri Bilgileri (Flattening - Düzleştirme)
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        // 5. Çalışan Bilgileri
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        // 6. Hizmet Bilgileri
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal ServicePrice { get; set; }

    }
}
