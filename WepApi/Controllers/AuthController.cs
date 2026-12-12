using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(IAuthService authService) : BaseApiController
    {
        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto>> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await authService.LoginAsync(dto);
            if (result == null)
                return Unauthorized("GirisNo veya şifre hatalı.");

            return Ok(result);
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var tokenResult = await authService.ChangePasswordAsync(GetCurrentUserId(), dto);
            if (tokenResult == null)
                return BadRequest("Mevcut şifre hatalı veya kullanıcı bulunamadı.");

            return Ok(new { message = "Şifre başarıyla değiştirildi.", token = tokenResult });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await authService.LogoutAsync(GetCurrentUserId());
            return Ok(new { message = "Çıkış yapıldı ve oturum sonlandırıldı." });
        }
    }
}
