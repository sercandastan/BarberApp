using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.ServiceDto
{
    public class ServiceCreateDto
    {
        public string ServiceName { get; set; }

        public decimal Price { get; set; }

        public TimeSpan Duration { get; set; }

        public bool IsActive { get; set; }
    }
}
