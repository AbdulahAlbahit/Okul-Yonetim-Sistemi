using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class SinifController(ISinifService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<SinifDetailDto>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            var result = await service.GetPagedAsync(page, pageSize, search);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SinifDetailDto>> GetById(int id)
        {
            var sinif = await service.GetSinifByIdAsync(id);
            if (sinif == null)
                return NotFound("Sınıf bulunamadı.");
            return Ok(sinif);
        }

        [HttpGet("by-no/{sinifNo}")]
        public async Task<ActionResult<SinifDetailDto>> GetBySinifNo(string sinifNo)
        {
            var sinif = await service.GetSinifBySinifNoAsync(sinifNo);
            if (sinif == null)
                return NotFound("Sınıf bulunamadı.");
            return Ok(sinif);
        }

        [HttpPost]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<SinifDetailDto>> Create([FromBody] CreateAndUpdateSinifDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdSinif = await service.AddSinifAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = createdSinif.Sinif_Id }, createdSinif);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<SinifDetailDto>> Update(int id, [FromBody] CreateAndUpdateSinifDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedSinif = await service.UpdateSinifAsync(id, updateDto);
            if (updatedSinif == null)
                return NotFound("Güncellenecek sınıf bulunamadı.");

            return Ok(updatedSinif);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteSinifAsync(id);
            if (!result)
                return NotFound("Silinecek sınıf bulunamadı.");

            return NoContent();
        }
    }
}
