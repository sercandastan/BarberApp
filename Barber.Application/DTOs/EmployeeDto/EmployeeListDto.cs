using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.EmployeeDto
{
    public class EmployeeListDto
    {
        //Randevu ekranında veya "Ekibimiz" sayfasında gösterilecek veriler.    

        public int Id { get; set; }

        public string FullName { get; set; }

        public string Title { get; set; }

        public string PhotoUrl { get; set; }


        public bool IsBookable { get; set; } // Müşteri randevu alırken o çalışan müsait mi veya aktif mi kontrolü için.








    }
}
