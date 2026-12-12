using Application.CreationDto;
using Application.IServices;
using Application.UpdateDto;
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class DevamsizlikController(IDevamsizlikService service) : BaseApiController
    {
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await service.GetByIdAsync(id);
            if (entity == null) return NotFound($"ID={id} olan devamsızlık kaydı bulunamadı.");
            return Ok(entity);
        }

        [HttpGet("ogrenci/{ogrenciId:int}")]
        public async Task<IActionResult> GetByOgrenci(int ogrenciId, [FromQuery] int? donemId = null)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != ogrenciId)
                return Forbidden("Yalnızca kendi devamsızlık kayıtlarınızı görüntüleyebilirsiniz.");

            var list = await service.GetByOgrenciIdAsync(ogrenciId, donemId);
            return Ok(list);
        }

        [HttpGet("ogrenci/{ogrenciId:int}/ozet")]
        public async Task<IActionResult> GetOzet(int ogrenciId, [FromQuery] int? donemId = null)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != ogrenciId)
                return Forbidden("Yalnızca kendi devamsızlık özetinizi görüntüleyebilirsiniz.");

            var ozet = await service.GetOzetAsync(ogrenciId, donemId);
            if (ozet == null) return NotFound($"ID={ogrenciId} olan öğrenci bulunamadı.");
            return Ok(ozet);
        }

        [HttpGet("sinif/{sinifId:int}/tarih/{tarih}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<IActionResult> GetBySinifAndTarih(int sinifId, DateOnly tarih)
        {
            var list = await service.GetBySinifAndTarihAsync(sinifId, tarih);
            return Ok(list);
        }

        [HttpPost]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Create([FromBody] CreateDevamsizlikDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await service.AddAsync(dto, GetCurrentUserId(), GetCurrentPersonelId());
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("toplu")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<IActionResult> CreateBulk([FromBody] BulkDevamsizlikDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var createdList = await service.AddTopluYoklamaAsync(dto, GetCurrentUserId(), GetCurrentPersonelId());
            return Ok(createdList);
        }

        [HttpPut("{id:int}/ozurlu-yap")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> OzurluYap(int id, [FromBody] OzurluYapDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await service.OzurluYapAsync(id, dto);
            if (updated == null) return NotFound($"ID={id} olan devamsızlık kaydı bulunamadı.");
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            if (!result) return NotFound($"ID={id} olan devamsızlık kaydı bulunamadı.");
            return NoContent();
        }
    }
}
