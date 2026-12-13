using Application.CreationDto;
using Application.DetailDto;
using Domain.Entity;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IAuthService
    {
        Task<TokenResponseDto?> LoginAsync(LoginDto loginDto);
        Task<TokenResponseDto?> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task LogoutAsync(int userId);
        Task CreateUserForOgrenciAsync(Ogrenci ogrenci);
        Task CreateUserForPersonelAsync(Personel personel);
    }
}
