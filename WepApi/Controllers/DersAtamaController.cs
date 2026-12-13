using Application.CreationDto;
using Application.IServices;
using Application.UpdateDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class DersAtamaController(IDersAtamaService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? akademikYilId = null)
        {
            var list = await service.GetAllAsync(akademikYilId);
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await service.GetByIdAsync(id);
            if (item == null) return NotFound($"ID={id} olan ders ataması bulunamadı.");
            return Ok(item);
        }

        [HttpGet("by-sinif/{sinifId:int}")]
        public async Task<IActionResult> GetBySinif(int sinifId, [FromQuery] int? akademikYilId = null)
        {
            var list = await service.GetBySinifIdAsync(sinifId, akademikYilId);
            return Ok(list);
        }

        [HttpGet("by-hoca/{personelId:int}")]
        public async Task<IActionResult> GetByPersonel(int personelId, [FromQuery] int? akademikYilId = null)
        {
            var list = await service.GetByPersonelIdAsync(personelId, akademikYilId);
            return Ok(list);
        }

        [HttpPost]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Create([FromBody] CreateDersAtamaDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDersAtamaDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await service.UpdateAsync(id, dto);
            if (updated == null) return NotFound($"ID={id} olan ders ataması bulunamadı.");
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await service.DeleteAsync(id);
            if (!deleted) return NotFound($"ID={id} olan ders ataması bulunamadı.");
            return NoContent();
        }
    }
}
