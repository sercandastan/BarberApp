using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.ServiceDto
{
    public class ServiceListResponseDto
    {
        public int Id { get; set; }

        public string ServiceName { get; set; }

        public decimal Price  { get; set; }

        public int DurationMinutes { get; set; }
    }
}
