using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Repositories
{
    public class AppointmentRepository(BarberDbContext context) :
        BaseRepository<Appointment>(context), IAppointmentRepository;
    
    
}
