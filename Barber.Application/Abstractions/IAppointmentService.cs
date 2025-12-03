using Barber.Application.DTOs.AppointmentDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.Abstractions
{
    public interface IAppointmentService
    {
        public Task<int> CreateAppointmentAsync(AppointmentCreateDto dto);

        public Task<bool> DeleteAppointmentAsync(int id);

    }
}
