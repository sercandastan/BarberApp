using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using Barber.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Repositories.Concretes
{
    public class AppointmentRepository(BarberDbContext context) :
        BaseRepository<Appointment>(context), IAppointmentRepository
    {


        public async Task<bool> IsTimeSlotBookedAsync(int employeeId, DateTime startTime, DateTime endTime, int? excludeAppointmentId = null)
        {
            // Not: _table yerine Table property'si (public/protected) kullanmak daha güvenlidir.
            // Eğer BaseRepository'de _table protected ise _table kalabilir.

            return await _table.AnyAsync(a =>
                a.EmployeeId == employeeId &&
                a.Status != Domain.Enums.Status.Deleted &&
                a.AppointmentStatus != Domain.Enums.AppointmentStatus.Canceled &&

                // Kendi kendini engellememesi için (Update senaryosu)
                (excludeAppointmentId == null || a.Id != excludeAppointmentId) &&

                // Zaman Çakışması Formülü (Doğru)
                a.StartTime < endTime && a.EndTime > startTime
            );
        }
    }
}
