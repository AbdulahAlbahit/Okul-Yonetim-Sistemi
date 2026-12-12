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
    [Authorize]
    public class DersController(IDersService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<DersDetailDto>>> GetAllDersAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            var result = await service.GetPagedAsync(page, pageSize, search);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DersDetailDto>> GetDersByIdAsync(int id)
        {
            var ders = await service.GetDersByIdAsync(id);
            if (ders == null)
                return NotFound("Bu id'ye sahip ders bulunamadı.");

            return Ok(ders);
        }

        [HttpGet("by-name/{name}")]
        public async Task<ActionResult<DersDetailDto>> GetDersByNameAsync(string name)
        {
            var ders = await service.GetDersByName(name);
            if (ders == null)
                return NotFound("Ders bulunamadı.");

            return Ok(ders);
        }

        [HttpPost]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<DersDetailDto>> AddDersAsync([FromBody] CreateAndUpdateDersDto ders)
        {
            if (ders == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var detail = await service.AddDersAsync(ders);
            return CreatedAtAction(nameof(GetDersByIdAsync), new { id = detail.Ders_Id }, detail);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<DersDetailDto>> UpdateDers(int id, [FromBody] CreateAndUpdateDersDto ders)
        {
            if (ders == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var detail = await service.UpdateDersAsync(ders, id);
            if (detail == null)
                return NotFound("Güncellenecek ders bulunamadı.");

            return Ok(detail);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> DeleteDersAsync(int id)
        {
            var deleted = await service.DeleteDersAsync(id);
            if (!deleted)
                return NotFound("Silinecek ders bulunamadı.");

            return NoContent();
        }
    }
}
