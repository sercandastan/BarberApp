using Barber.Application.Abstractions;
using Barber.Application.DTOs.AuthDto;
using Barber.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.Services
{
    public class AuthManager : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthManager(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ITokenService tokenService, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }

        public async Task<TokenResponseDto> LoginAsync(LoginUserDto dto)
        {
            //1. Kullanıcıyı email ile bul
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null) return null;

            //2. Parolayı kontrol et
            // false parametresi: "Şifre yanlışsa hesabı kilitleme" demek (Lockout)

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);

            if (!result.Succeeded) return null;

            //3. Kullanıcının rollerini al
            var roles = await _userManager.GetRolesAsync(user);
            var userRole = roles.FirstOrDefault(); //ilk rolü alır

            //4.Token oluştur
            var token = _tokenService.CreateToken(user, userRole);

            //5.Expiration Süresini config'den oku (frontend ile uyumlu olması için)
            int expirationMinutes = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"]);

            //6.Cevabın dtosunu oluştur
            return new TokenResponseDto
            {
                AccessToken = token,
                Expiration = DateTime.UtcNow.AddMinutes(expirationMinutes),
                Role = userRole,
                UserId = user.Id
            };



        }
    }
}
