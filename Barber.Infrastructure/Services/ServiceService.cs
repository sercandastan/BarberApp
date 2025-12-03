using AutoMapper;
using Barber.Application.Abstractions;
using Barber.Application.DTOs.ServiceDto;
using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _repository;
        private readonly IMapper _mapper;

        public ServiceService(IServiceRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> CreateServiceAsync(ServiceCreateDto dto)
        {
            var service = _mapper.Map<Service>(dto);
            return await _repository.AddAsync(service);
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public Task<IEnumerable<Service>> GetServicesAsync()
        {
            throw new NotImplementedException();
        }
    }
}
