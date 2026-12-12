using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Application.UpdateDto;
using Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class PersonelController(IPersonelService service) : BaseApiController
    {
        [HttpPost]
        [Authorize(Roles = "Mudur")]
        public async Task<ActionResult<PersonelDetailDto>> AddPersonelAsync([FromBody] CreatedPersonelDto personel)
        {
            if (personel == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var per = await service.AddPersonelAsync(personel);
            return CreatedAtAction(nameof(GetPersonelByIdAsync), new { id = per.PerId }, per);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<PersonelDetailDto>>> GetAllPersonelsAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            var result = await service.GetPagedAsync(page, pageSize, search);
            if (User.IsInRole(nameof(Role.Ogrenci)))
            {
                foreach (var item in result.Items)
                {
                    item.email = null;
                    item.age = null;
                }
            }
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PersonelDetailDto>> GetPersonelByIdAsync(int id)
        {
            var personel = await service.GetPersonelByIdAsync(id);
            if (personel == null)
                return NotFound("Bu id ile bulunan bir personel yok.");

            if (User.IsInRole(nameof(Role.Ogrenci)))
            {
                personel.email = null;
                personel.age = null;
            }

            return Ok(personel);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Mudur")]
        public async Task<ActionResult<PersonelDetailDto>> UpdatePersonelAsync(int id, [FromBody] UpdatePersonelDto personel)
        {
            if (personel == null || !ModelState.IsValid)
                return BadRequest(ModelState);

            var per = await service.UpdatePersonelAsync(personel, id, GetCurrentUserId(), GetCurrentGirisNo());
            if (per == null)
                return NotFound("Güncellenecek personel bulunamadı.");

            return Ok(per);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Mudur")]
        public async Task<IActionResult> DeletePersonelAsync(int id)
        {
            var deleted = await service.DeletePersonelByIdAsync(id, GetCurrentUserId(), GetCurrentGirisNo());
            if (!deleted)
                return NotFound("Silinecek personel bulunamadı.");

            return NoContent();
        }
    }
}
