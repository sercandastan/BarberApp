using Barber.Domain.Abstractions;
using Barber.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Domain.Entities
{
    public class Service :IEntity
    {

        public int Id { get; set; }
        public string ServiceName { get; set; }
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        public decimal Price { get; set; }

        public TimeSpan Duration { get; set; }

        //IEntity
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Status? Status { get; set; }


        //Navigation Property

        public ICollection<Appointment> Appointments { get; set; }
 
    }
}
