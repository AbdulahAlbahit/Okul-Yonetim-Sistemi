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
    public class OgrenciSinavController(IOgrenciSinavService service) : BaseApiController
    {
        [HttpGet]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<List<OgrenciSinavDetailDto>>> GetAll()
        {
            var list = await service.GetAllOgrenciSinavAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OgrenciSinavDetailDto>> GetById(int id)
        {
            var sinav = await service.GetOgrenciSinavByIdAsync(id);
            if (sinav == null)
                return NotFound("Bu id ile öğrenci sınav (not) kaydı bulunamadı.");

            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != sinav.Ogrenci_id)
                return Forbidden("Yalnızca kendi sınav notunuzu görüntüleyebilirsiniz.");

            return Ok(sinav);
        }

        [HttpGet("by-sinav/{sinavId:int}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<List<OgrenciSinavDetailDto>>> GetBySinav(int sinavId)
        {
            var list = await service.GetOgrenciSinavlarBySinavIdAsync(sinavId);
            return Ok(list);
        }

        [HttpGet("by-ogrenci/{ogrenciId:int}")]
        public async Task<ActionResult<List<OgrenciSinavDetailDto>>> GetByOgrenci(int ogrenciId)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != ogrenciId)
                return Forbidden("Yalnızca kendi sınav notlarınızı görüntüleyebilirsiniz.");

            var list = await service.GetOgrenciSinavlarByOgrenciIdAsync(ogrenciId);
            return Ok(list);
        }

        [HttpGet("durum/{ogrenciId:int}/ders/{dersId:int}")]
        public async Task<ActionResult<OgrenciDersSonucDto>> GetDurum(int ogrenciId, int dersId, [FromQuery] int? donemId = null)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != ogrenciId)
                return Forbidden("Yalnızca kendi ders sonucunuzu görüntüleyebilirsiniz.");

            var sonuc = await service.CalculatePassStatusAsync(ogrenciId, dersId, donemId);
            if (sonuc == null)
                return NotFound("Bu öğrenciye ait bu ders için herhangi bir sınav kaydı bulunamadı.");

            return Ok(sonuc);
        }

        [HttpGet("genel-ortalama/{ogrenciId:int}")]
        public async Task<ActionResult<OgrenciGenelOrtalamaDto>> GetGenelOrtalama(int ogrenciId, [FromQuery] int? donemId = null)
        {
            if (User.IsInRole(nameof(Role.Ogrenci)) && GetCurrentOgrenciId() != ogrenciId)
                return Forbidden("Yalnızca kendi genel ortalamanızı görüntüleyebilirsiniz.");

            var sonuc = await service.CalculateGenelOrtalamaAsync(ogrenciId, donemId);
            if (sonuc == null)
                return NotFound($"ID={ogrenciId} olan öğrenci bulunamadı.");

            return Ok(sonuc);
        }

        [HttpPost]
        [Authorize(Roles = "Ogretmen")]
        public async Task<ActionResult<OgrenciSinavDetailDto>> Create([FromBody] CreateOgrenciSinavDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var personelId = GetCurrentPersonelId();
            if (!personelId.HasValue)
                return Forbidden("Öğretmen kimliği doğrulanamadı.");

            var created = await service.AddOgrenciSinavAsync(createDto, personelId.Value, GetCurrentUserId(), GetCurrentGirisNo());
            return CreatedAtAction(nameof(GetById), new { id = created.Ogrenci_Sinav_Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Ogretmen")]
        public async Task<ActionResult<OgrenciSinavDetailDto>> Update(int id, [FromBody] UpdateOgrenciSinavDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var personelId = GetCurrentPersonelId();
            if (!personelId.HasValue)
                return Forbidden("Öğretmen kimliği doğrulanamadı.");

            var updated = await service.UpdateOgrenciSinavAsync(id, updateDto, personelId.Value, GetCurrentUserId(), GetCurrentGirisNo());
            if (updated == null)
                return NotFound("Güncellenecek öğrenci sınav (not) kaydı bulunamadı.");

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Ogretmen")]
        public async Task<IActionResult> Delete(int id)
        {
            var personelId = GetCurrentPersonelId();
            if (!personelId.HasValue)
                return Forbidden("Öğretmen kimliği doğrulanamadı.");

            var result = await service.DeleteOgrenciSinavAsync(id, personelId.Value, GetCurrentUserId(), GetCurrentGirisNo());
            if (!result)
                return NotFound("Silinecek öğrenci sınav (not) kaydı bulunamadı.");

            return NoContent();
        }
    }
}
