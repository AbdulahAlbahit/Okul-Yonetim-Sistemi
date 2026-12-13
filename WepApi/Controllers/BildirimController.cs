using Application.CreationDto;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class BildirimController(IBildirimService service) : BaseApiController
    {
        [HttpGet("benim")]
        public async Task<IActionResult> GetMyNotifications([FromQuery] bool sadeceOkunmamis = false)
        {
            int userId = GetCurrentUserId();
            var list = sadeceOkunmamis
                ? await service.GetUnreadByUserIdAsync(userId)
                : await service.GetByUserIdAsync(userId);
            return Ok(list);
        }

        [HttpGet("okunmamis-sayisi")]
        public async Task<IActionResult> GetUnreadCount()
        {
            int userId = GetCurrentUserId();
            int count = await service.GetUnreadCountAsync(userId);
            return Ok(new { okunmamisSayisi = count });
        }

        [HttpPost("manuel")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<IActionResult> SendManual([FromBody] CreateManuelBildirimDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await service.SendManualAsync(
                dto,
                GetCurrentUserId(),
                GetCurrentPersonelId(),
                GetCurrentRole());
            return Ok(result);
        }

        [HttpPatch("{id:int}/okundu")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var result = await service.MarkAsReadAsync(id, GetCurrentUserId());
            if (!result) return NotFound($"ID={id} olan bildirim bulunamadı.");
            return NoContent();
        }

        [HttpPatch("tumunu-okundu-yap")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            int count = await service.MarkAllAsReadAsync(GetCurrentUserId());
            return Ok(new { okunduIsaretlenen = count });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isMudur = User.IsInRole("Mudur");
            var result = await service.DeleteAsync(id, GetCurrentUserId(), isMudur);
            if (!result) return NotFound($"ID={id} olan bildirim bulunamadı.");
            return NoContent();
        }
    }
}
