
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

        public string Title { get; set; }

        public string Bio { get; set; }

        public string PhotoUrl { get; set; }

        public bool IsBookable { get; set; }

        public string WorkScheduleJson { get; set; }




        //IEntity
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Status? Status { get; set; }



        //Related Foreign Key ve Navigation Property
        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public ICollection<Appointment> Appointments { get; set; }

        public ICollection<Service> Services { get; set; }

    }
}
