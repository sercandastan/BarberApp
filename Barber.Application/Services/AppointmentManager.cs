using AutoMapper;
using Barber.Application.Abstractions;
using Barber.Application.DTOs.AppointmentDto;
using Barber.Domain.Entities;
using Barber.Domain.Enums;
using Barber.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.Services
{
    public class AppointmentManager : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;

        public AppointmentManager(IAppointmentRepository repository, IServiceRepository serviceRepository, IMapper mapper)
        {
            _repository = repository;
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }
        // 1. LİSTELEME
        public async Task<IEnumerable<AppointmentListDto>> GetAllAsync()
        {
            var appointments =  await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<AppointmentListDto>>(appointments);
        }

        // 2. TEK KAYIT GETİRME
        public async Task<AppointmentListDto> GetByIdAsync(int id)
        {
            var appointment = await  _repository.GetByIdAsync(id);
            if(appointment ==null) return null;
            return _mapper.Map<AppointmentListDto>(appointment);


        }

        // 3. EKLEME
        public async Task<int> CreateAsync(AppointmentCreateDto dto)
        {
            // Seçilen Hizmeti Getirir (Süresini öğrenmek için)
            var service = await _serviceRepository.GetByIdAsync(dto.ServiceId);
            if (service == null)
            {
                throw new Exception("The selected service was not found.");
            }

            //Randevu Bitiş Saatini Hesaplar (Başlangıç Saati + Hizmet Süresi = Bitiş Saati)
            DateTime startTime = dto.StartTime;
            DateTime endTime = startTime.Add(service.Duration);

            //Çakışma Kontrolü (Booking Conflict Check)
            bool isBooked = await _repository.IsTimeSlotBookedAsync(dto.EmployeeId, startTime, endTime);

            if (isBooked)
            {
                throw new Exception("The selected time slot is already booked for the chosen employee.");
            }

           
            var appointment = _mapper.Map<Appointment>(dto);

            //Eksik Bilgileri ve Statüleri Tamamla
            appointment.EndTime = endTime;
            appointment.Status = Status.Active;            
            appointment.AppointmentStatus = AppointmentStatus.Pending;
           
            return await _repository.AddAsync(appointment);

        }

        // 4. GÜNCELLEME
        public async Task<bool> UpdateAsync(AppointmentUpdateDto dto)
        {
            // 1. Mevcut randevuyu bul
            var existingAppointment = await _repository.GetByIdAsync(dto.Id);
            if (existingAppointment == null) return false;

            // 2. Yeni tarih/saat veya hizmet değiştiyse çakışma kontrolü yapmalıyız
            // (Performans için sadece saat/tarih değişmişse kontrol et diyebilirsin ama güvenlik için her zaman yapmak iyidir)

            // a) Hizmet süresini tekrar hesapla (Belki hizmeti de değiştirdi?)
            var service = await _serviceRepository.GetByIdAsync(dto.ServiceId);
            if (service == null) throw new Exception("Service not found");

            DateTime newStartTime = dto.StartTime;
            DateTime newEndTime = newStartTime.Add(service.Duration);

            // b) ÇAKIŞMA KONTROLÜ (YENİ KISIM) 
            // Dördüncü parametreye 'dto.Id' veriyoruz. 
            // Böylece sistem: "Bu ID hariç diğer randevulara bak" diyor.
            bool isBooked = await _repository.IsTimeSlotBookedAsync(
                dto.EmployeeId,
                newStartTime,
                newEndTime,
                dto.Id // <--- İŞTE BURASI YENİ! Kendi ID'sini hariç tutuyoruz.
            );

            if (isBooked)
            {
                throw new Exception("The selected time slot is already booked.");
            }

            _mapper.Map(dto, existingAppointment);

            existingAppointment.EndTime = newEndTime;

            return await _repository.UpdateAsync(existingAppointment);
        }

        // 5. SİLME
        public async Task<bool> RemoveAsync(int id)
        {
            // Önce kayıt var mı diye kontrol ediyor
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null)
            {
                return false;
            }
            return await _repository.DeleteAsync(id);
        }


    }
}
