using Barber.Application.DTOs.ServiceDto;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.Abstractions
{
    public interface IServiceService
    {
        public Task<IEnumerable<ServiceListResponseDto>> GetAllAsync();
        public Task<ServiceListResponseDto> GetByIdAsync(int id);
        public Task<int> CreateAsync(ServiceCreateDto dto);
        public Task<bool> UpdateAsync(ServiceUpdateDto dto);
        public Task<bool> RemoveAsync(int id);                
           
    }
}
