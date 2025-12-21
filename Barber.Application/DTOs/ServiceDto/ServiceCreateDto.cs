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

        public int Duration { get; set; } // Dakika cinsinden (Örn: 30)

        public bool IsActive { get; set; } = true; //Yeni eklenen hizmet varsayılan aktif olsun
    }
}
