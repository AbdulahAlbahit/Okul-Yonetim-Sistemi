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
    public class MufredatController(IMufredatService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int? akademikYilId = null, [FromQuery] int? seviye = null, [FromQuery] string? alan = null)
        {
            var list = await service.GetAllAsync(akademikYilId, seviye, alan);
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await service.GetByIdAsync(id);
            if (item == null) return NotFound($"ID={id} olan müfredat kaydı bulunamadı.");
            return Ok(item);
        }

        [HttpPost]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Create([FromBody] CreateMufredatDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMufredatDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await service.UpdateAsync(id, dto);
            if (updated == null) return NotFound($"ID={id} olan müfredat kaydı bulunamadı.");
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await service.DeleteAsync(id);
            if (!deleted) return NotFound($"ID={id} olan müfredat kaydı bulunamadı.");
            return NoContent();
        }
    }
}
