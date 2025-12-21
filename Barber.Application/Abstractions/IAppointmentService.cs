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
        public Task<IEnumerable<AppointmentListDto>> GetAllAsync();
        public Task<AppointmentListDto> GetByIdAsync(int id);
        public Task<int> CreateAsync(AppointmentCreateDto dto);
        public Task<bool> UpdateAsync(AppointmentUpdateDto dto);
        public Task<bool> RemoveAsync(int id);

    }
}
