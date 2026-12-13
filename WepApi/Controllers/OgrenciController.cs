using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Application.UpdateDto;
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class OgrenciController(IOgrenciService service) : BaseApiController
    {
        [HttpGet]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<PagedResultDto<OgrenciDetailDto>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            var result = await service.GetPagedAsync(page, pageSize, search);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OgrenciDetailDto>> GetById(int id)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != id)
                return Forbidden("Yalnızca kendi bilgilerinizi görüntüleyebilirsiniz.");

            var ogrenci = await service.GetOgrenciByIdAsync(id);
            if (ogrenci == null)
                return NotFound("Bu id ile öğrenci bulunamadı.");
            return Ok(ogrenci);
        }

        [HttpGet("by-no/{ogrenciNo}")]
        public async Task<ActionResult<OgrenciDetailDto>> GetByNo(string ogrenciNo)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentGirisNo() != ogrenciNo)
                return Forbidden("Yalnızca kendi bilgilerinizi görüntüleyebilirsiniz.");

            var ogrenci = await service.GetOgrenciByNoAsync(ogrenciNo);
            if (ogrenci == null)
                return NotFound("Bu numaraya ait öğrenci bulunamadı.");
            return Ok(ogrenci);
        }

        [HttpGet("by-sinif/{sinifId:int}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<List<OgrenciDetailDto>>> GetBySinif(int sinifId)
        {
            var list = await service.GetOgrencilerBySinifIdAsync(sinifId);
            return Ok(list);
        }

        [HttpGet("by-veli/{veliId:int}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<List<OgrenciDetailDto>>> GetByVeli(int veliId)
        {
            var list = await service.GetOgrencilerByVeliIdAsync(veliId);
            return Ok(list);
        }

        [HttpGet("{id:int}/kayit-gecmisi")]
        public async Task<ActionResult<List<OgrenciKayitDetailDto>>> GetKayitGecmisi(int id)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != id)
                return Forbidden("Yalnızca kendi kayıt geçmişinizi görüntüleyebilirsiniz.");

            var list = await service.GetKayitGecmisiAsync(id);
            return Ok(list);
        }

        [HttpPost]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<OgrenciDetailDto>> Create([FromBody] CreateOgrenciDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await service.AddOgrenciAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<OgrenciDetailDto>> Update(int id, [FromBody] UpdateOgrenciDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await service.UpdateOgrenciAsync(id, updateDto);
            if (updated == null)
                return NotFound("Güncellenecek öğrenci bulunamadı.");

            return Ok(updated);
        }

        [HttpPost("{id:int}/nakil")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<OgrenciDetailDto>> NakilEt(int id, [FromBody] NakilOgrenciDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await service.NakilEtAsync(id, dto, GetCurrentUserId(), GetCurrentGirisNo());
            if (updated == null)
                return NotFound("Nakil edilecek öğrenci bulunamadı.");

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteOgrenciAsync(id, GetCurrentUserId(), GetCurrentGirisNo());
            if (!result)
                return NotFound("Silinecek öğrenci bulunamadı.");

            return NoContent();
        }
    }
}
