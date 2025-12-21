using Barber.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Domain.Repositories
{
    public interface IAppointmentRepository : IBaseRepository<Appointment>
    {

        Task<bool> IsTimeSlotBookedAsync(int employeeId, DateTime startTime, DateTime endTime, int? excludeAppointmentId = null);
    }
}
