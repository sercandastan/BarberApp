using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.DTOs.AuthDto
{
    public class TokenResponseDto
    {
        public string AccessToken { get; set; }

        public DateTime Expiration { get; set; }

        public string Role { get; set; } // Kullanıcının rolü ne? (Frontend yönlendirmesi için önemli)

        public int UserId { get; set; }
    }
}
