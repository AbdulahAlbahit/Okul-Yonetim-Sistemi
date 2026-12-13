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
    public class VeliController(IVeliService service) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<VeliDetailDto>> AddVeliAsync([FromBody] UpdateAndCreateVeli veli)
        {
            if (veli == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var detailVeli = await service.AddVeli(veli);
            return CreatedAtAction(nameof(GetById), new { id = detailVeli.Veli_Id }, detailVeli);
        }

        [HttpGet]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<PagedResultDto<VeliDetailDto>>> GetPaged(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            var result = await service.GetPagedAsync(page, pageSize, search);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<VeliDetailDto>> GetById(int id)
        {
            var veli = await service.GetVeliById(id);
            if (veli == null)
                return NotFound("Veli kaydı bulunamadı.");

            return Ok(veli);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<VeliDetailDto>> UpdateVeliAsync(int id, [FromBody] UpdateAndCreateVeli veli)
        {
            if (veli == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedVeli = await service.UpdateVeli(veli, id);
            if (updatedVeli == null)
                return NotFound("Veli bulunamadı.");

            return Ok(updatedVeli);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> DeleteVeli(int id)
        {
            var deleted = await service.DeleteVeli(id);
            if (!deleted)
                return NotFound("Silinecek veli bulunamadı.");

            return NoContent();
        }
    }
}
