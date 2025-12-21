using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.AppointmentDto
{
    public class AppointmentCreateDto
    {
        // Normalde kullanıcı giriş yaptığında ID'yi token'dan alırız.
        // Ancak Admin paneli üzerinden başkasına randevu alma ihtimaline karşı
        // buraya CustomerId koymak esneklik sağlar.
        public int CustomerId { get; set; }

        public int EmployeeId { get; set; }

        public int ServiceId { get; set; }

        public DateTime StartTime { get; set; }

        public string? CustomerNotes { get; set; }
    }
}
