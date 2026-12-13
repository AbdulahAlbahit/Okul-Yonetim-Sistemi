using Domain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;

namespace WepApi.Controllers
{
    public abstract class BaseApiController : ControllerBase
    {
        protected ObjectResult Forbidden(string message) =>
            StatusCode(StatusCodes.Status403Forbidden, message);

        protected int GetCurrentUserId()
        {
            var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(value) || !int.TryParse(value, out int userId))
                throw new UnauthorizedAccessException("Kullanıcı kimliği doğrulanamadı.");
            return userId;
        }

        protected string? GetCurrentGirisNo() =>
            User.FindFirst(ClaimTypes.Name)?.Value;

        protected int? GetCurrentPersonelId()
        {
            var value = User.FindFirst("PersonelId")?.Value;
            return int.TryParse(value, out int personelId) ? personelId : null;
        }

        protected int? GetCurrentOgrenciId()
        {
            var value = User.FindFirst("OgrenciId")?.Value;
            return int.TryParse(value, out int ogrenciId) ? ogrenciId : null;
        }

        protected Role GetCurrentRole()
        {
            var value = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(value) || !Enum.TryParse<Role>(value, out var role))
                throw new UnauthorizedAccessException("Kullanıcı rolü doğrulanamadı.");
            return role;
        }
    }
}
