using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.ServiceDto
{
    public class ServiceListResponseDto
    {
        //Müşteriye veya Admin'e hizmet listesini gösterirken kullanacağımız paket.
        public int Id { get; set; }

        public string ServiceName { get; set; }

        public decimal Price  { get; set; }

        public int Duration { get; set; }

        public bool IsActive { get; set; }
    }
}
