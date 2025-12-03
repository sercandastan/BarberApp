
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Domain.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //Navigation Properties

        public Employee EmployeeDetails { get; set; }

        public ICollection<Appointment> CustomerAppointments { get; set; }
        //Bu alan, kullanıcının müşteri olarak aldığı tüm randevuları temsil eder.
        public ICollection<Appointment> EmployeeAppointments { get; set; }
        //Bu alan, kullanıcının çalışana bağlı randevularını temsil eder

    }
}
