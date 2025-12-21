using Barber.Application.Abstractions;
using Barber.Application.DTOs.AppointmentDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Barber.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }
        [HttpPost]
        public async Task<IActionResult> Create (AppointmentCreateDto dto)
        {
            // 1. Token içindeki "NameIdentifier" (Bizim UserId) bilgisini oku
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if(string.IsNullOrEmpty(userIdString)) return Unauthorized("Authentication failed");

            // 2. DTO'daki CustomerId'yi Token'dan gelen ID ile ez
            dto.CustomerId = int.Parse(userIdString);

            // 3. Randevu oluşturma servisini çağır
            try
            {
                await _appointmentService.CreateAsync(dto);
                return Ok(new { Message = "Appointment created successfully." });
            }
            catch (Exception ex)
            {
                
                return BadRequest(new { Message = ex.Message });
            }
        }

    }
}
