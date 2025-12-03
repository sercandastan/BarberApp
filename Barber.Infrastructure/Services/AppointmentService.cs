using AutoMapper;
using Barber.Application.Abstractions;
using Barber.Application.DTOs.AppointmentDto;
using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> CreateAppointmentAsync(AppointmentCreateDto dto)
        {
            var appointment = _mapper.Map<Appointment>(dto);
            return await _repository.AddAsync(appointment);

        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}

