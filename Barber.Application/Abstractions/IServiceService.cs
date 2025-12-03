using Barber.Application.DTOs.ServiceDto;
using Barber.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.Abstractions
{
    public interface IServiceService
    {
        public Task<int> CreateServiceAsync(ServiceCreateDto dto);

        public Task<bool> DeleteServiceAsync(int id);

        public Task<IEnumerable<Service>> GetServicesAsync();
    }
}
