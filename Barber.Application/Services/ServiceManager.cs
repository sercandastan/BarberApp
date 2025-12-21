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

namespace Barber.Application.Services
{
    public class ServiceManager : IServiceService
    {
        private readonly IServiceRepository _repository;
        private readonly IMapper _mapper;

        public ServiceManager(IServiceRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // 1. LİSTELEME
        public async Task<IEnumerable<ServiceListResponseDto>> GetAllAsync()
        {
            var services = await _repository.GetAllAsync();

            return _mapper.Map<IEnumerable<ServiceListResponseDto>>(services);
            
        }
        // 2. TEK KAYIT GETİRME
        public async Task<ServiceListResponseDto> GetByIdAsync(int id)
        {
            var service = await _repository.GetByIdAsync(id);
            if (service == null) return null; 
            return _mapper.Map<ServiceListResponseDto>(service);
        }

        // 3. EKLEME
        public async Task<int> CreateAsync(ServiceCreateDto dto)
        {
            var service = _mapper.Map<Service>(dto);
            return await _repository.AddAsync(service);
        }

        // 4. GÜNCELLEME
        public async Task<bool> UpdateAsync(ServiceUpdateDto dto)
        {
            var existingService = await _repository.GetByIdAsync(dto.Id);
            if (existingService != null)
            {
                _mapper.Map(dto, existingService);
               return await _repository.UpdateAsync(existingService);
                
            }
            return false;
        }

        // 5. SİLME
        public async Task<bool> RemoveAsync(int id)
        {
            var service = await _repository.GetByIdAsync(id);
            if (service == null)
            {
                return false;
            }

            return await _repository.DeleteAsync(id);
        }
    }
}
