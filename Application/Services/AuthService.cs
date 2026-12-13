using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Domain.Entity;
using Domain.Interface;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuthService(IUserRepo userRepo, IAuditLogService auditLogService, IConfiguration configuration) : IAuthService
    {
        public async Task<TokenResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await userRepo.GetByGirisNoAsync(dto.GirisNo);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            return BuildTokenResponse(user);
        }

        public async Task<TokenResponseDto?> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await userRepo.GetByIdAsync(userId);
            if (user == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                return null;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.IsFirstLogin = false;
            user.TokenVersion++;
            await userRepo.UpdateAsync(user);

            await auditLogService.LogAsync(user.Id, user.GirisNo, "SifreDegistirme", "User", user.Id.ToString());

            return BuildTokenResponse(user);
        }

        public async Task LogoutAsync(int userId)
        {
            var user = await userRepo.GetByIdAsync(userId);
            if (user == null) return;

            user.TokenVersion++;
            await userRepo.UpdateAsync(user);

            await auditLogService.LogAsync(user.Id, user.GirisNo, "Cikis", "User", user.Id.ToString());
        }

        public async Task CreateUserForOgrenciAsync(Ogrenci ogrenci)
        {
            if (await userRepo.GirisNoExistsAsync(ogrenci.Ogrenci_No))
                throw new InvalidOperationException($"'{ogrenci.Ogrenci_No}' giriş numarası başka bir kullanıcıya tanımlıdır.");

            var user = new User
            {
                GirisNo = ogrenci.Ogrenci_No,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(ogrenci.Ogrenci_No),
                Role = Role.Ogrenci,
                Ogrenci = ogrenci,
                IsFirstLogin = true,
                TokenVersion = 1
            };

            await userRepo.AddWithoutSaveAsync(user);
        }

        public async Task CreateUserForPersonelAsync(Personel personel)
        {
            if (await userRepo.GirisNoExistsAsync(personel.TC))
                throw new InvalidOperationException($"'{personel.TC}' giriş numarası başka bir kullanıcıya tanımlıdır.");

            var role = MapJobTitleToRole(personel.jobTitle);

            var user = new User
            {
                GirisNo = personel.TC,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(personel.TC),
                Role = role,
                personel_id = personel.PerId,
                IsFirstLogin = true,
                TokenVersion = 1
            };

            await userRepo.AddAsync(user);
        }

        public static Role MapJobTitleToRole(JobTitle jobTitle) => jobTitle switch
        {
            JobTitle.Mudur => Role.Mudur,
            JobTitle.MudurYardimci => Role.MudurYardimcisi,
            JobTitle.Ogretmen => Role.Ogretmen,
            _ => throw new InvalidOperationException("Geçersiz JobTitle")
        };

        private TokenResponseDto BuildTokenResponse(User user)
        {
            var token = GenerateJwtToken(user);
            return new TokenResponseDto
            {
                Token = token,
                Role = user.Role.ToString(),
                GirisNo = user.GirisNo,
                IsFirstLogin = user.IsFirstLogin,
                OgrenciId = user.Ogrenci_id,
                PersonelId = user.personel_id
            };
        }

        private string GenerateJwtToken(User user)
        {
            var jwtKey = configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key is not configured.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.GirisNo),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("TokenVersion", user.TokenVersion.ToString())
            };

            if (user.personel_id.HasValue)
                claims.Add(new Claim("PersonelId", user.personel_id.Value.ToString()));

            if (user.Ogrenci_id.HasValue)
                claims.Add(new Claim("OgrenciId", user.Ogrenci_id.Value.ToString()));

            var hours = int.Parse(configuration["Jwt:ExpirationHours"] ?? "8");

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(hours),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
