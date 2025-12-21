using Barber.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.AppointmentDto
{
    public class AppointmentUpdateDto
    {
        public int Id { get; set; } // Hangi randevu güncellenecek diye lazım
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; } // Güncellemede manuel bitiş saati girilebilir

        public int ServiceId { get; set; }
        public int EmployeeId { get; set; }

        // Randevu durumunu değiştirmek için (Örn: Beklemede -> Onaylandı)
        public AppointmentStatus Status { get; set; }
    }
}
