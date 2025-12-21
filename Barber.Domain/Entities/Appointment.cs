using Barber.Domain.Abstractions;
using Barber.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Domain.Entities
{
    public class Appointment :IEntity
    {
        public int Id { get; set; }


        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        //Appointment Status

        public AppointmentStatus AppointmentStatus { get; set; }


        //IEntity
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Status? Status { get; set; }


        //Related Foreign Keys - Navigation Properties
        public int CustomerId { get; set; }
        public AppUser Customer { get; set; }


        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public int ServiceId { get; set; }
        public Service Service { get; set; }

    }
}
