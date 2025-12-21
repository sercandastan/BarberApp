using Barber.Application.DTOs.AuthDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.Abstractions
{
    public interface IAuthService
    {
        Task<TokenResponseDto> LoginAsync(LoginUserDto dto);
    }
}
