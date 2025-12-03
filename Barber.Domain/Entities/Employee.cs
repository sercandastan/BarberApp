
using Barber.Domain.Abstractions;
using Barber.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Domain.Entities
{
    public class Employee : IEntity
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string WorkScheduleJson { get; set; }

        public bool IsBookable { get; set; }

        //IEntity
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Status? Status { get; set; }



        //Related Foreign Key
        public int AppUserId { get; set; }

        //Navigation Properties
        public ICollection<Appointment> Appointments { get; set; }

        public AppUser AppUser { get; set; }





    }
}
