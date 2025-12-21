using AutoMapper;
using Barber.Application.DTOs.ServiceDto;
using Barber.Domain.Abstractions;
using Barber.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.Mapper.AutoMapper
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            CreateMap<Service, ServiceListResponseDto>()
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => (int)src.Duration.TotalMinutes)); //(Entity'den DTO'ya: TimeSpan'i int'e çevir)

            CreateMap<ServiceCreateDto, Service>()
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => TimeSpan.FromMinutes(src.Duration))); //(DTO'dan Entity'ye: int'i TimeSpan'e çevir)

            CreateMap<ServiceUpdateDto, Service>()
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => TimeSpan.FromMinutes(src.Duration))); //(DTO'dan Entity'ye: int'i TimeSpan'e çevir)



        }
    }
}
