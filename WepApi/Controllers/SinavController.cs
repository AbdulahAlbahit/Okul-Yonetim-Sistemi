using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Application.UpdateDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class SinavController(ISinavService service) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<SinavDetailDto>>> GetAll()
        {
            var list = await service.GetAllSinavAsync();
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SinavDetailDto>> GetById(int id)
        {
            var sinav = await service.GetSinavByIdAsync(id);
            if (sinav == null)
                return NotFound("Bu id ile sınav bulunamadı.");
            return Ok(sinav);
        }

        [HttpGet("by-ders/{dersId:int}")]
        public async Task<ActionResult<List<SinavDetailDto>>> GetByDers(int dersId)
        {
            var list = await service.GetSinavlarByDersIdAsync(dersId);
            return Ok(list);
        }

        [HttpGet("by-hoca/{hocaId:int}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<List<SinavDetailDto>>> GetByHoca(int hocaId)
        {
            var list = await service.GetSinavlarByHocaIdAsync(hocaId);
            return Ok(list);
        }

        [HttpPost]
        [Authorize(Roles = "Ogretmen")]
        public async Task<ActionResult<SinavDetailDto>> Create([FromBody] CreateSinavDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var personelId = GetCurrentPersonelId();
            if (!personelId.HasValue)
                return Forbidden("Öğretmen kimliği doğrulanamadı.");

            var created = await service.AddSinavAsync(createDto, personelId.Value);
            return CreatedAtAction(nameof(GetById), new { id = created.Sinav_Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Ogretmen")]
        public async Task<ActionResult<SinavDetailDto>> Update(int id, [FromBody] UpdateSinavDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var personelId = GetCurrentPersonelId();
            if (!personelId.HasValue)
                return Forbidden("Öğretmen kimliği doğrulanamadı.");

            var updated = await service.UpdateSinavAsync(id, updateDto, personelId.Value);
            if (updated == null)
                return NotFound("Güncellenecek sınav bulunamadı.");

            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Ogretmen")]
        public async Task<IActionResult> Delete(int id)
        {
            var personelId = GetCurrentPersonelId();
            if (!personelId.HasValue)
                return Forbidden("Öğretmen kimliği doğrulanamadı.");

            var result = await service.DeleteSinavAsync(id, personelId.Value);
            if (!result)
                return NotFound("Silinecek sınav bulunamadı.");

            return NoContent();
        }
    }
}
