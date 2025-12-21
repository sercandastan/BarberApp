using Barber.Application.Abstractions;
using Barber.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Barber.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string CreateToken(AppUser user, string role)
        {
            // 1. Token'ın içine gömülecek bilgiler (Claims)
            var claims = new List<Claim>
            {
                // Kullanıcı ID'si
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                
                // Kullanıcı E-Postası (Name olarak da geçebilir)
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                
                // Kullanıcı Rolü (Admin, Employee vs.) -> Yetkilendirme için kritik!
                new Claim(ClaimTypes.Role, role),
                
                // Token ID (JTI) - Takip etmek için
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // 2. Gizli Anahtarı Getir
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]));

            // 3. İmzalama Algoritmasını Seç (HmacSha256 en yaygınıdır)
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. Token Ayarları (Kim üretti, kime üretti, ne zaman biter?)
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(double.Parse(_configuration["JwtSettings:ExpirationInMinutes"])),
                signingCredentials: creds
            );

            // 5. Token'ı String'e çevir ve döndür
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}