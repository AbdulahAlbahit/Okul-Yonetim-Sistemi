using Application.CreationDto;
using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class DuyuruController(IDuyuruService service) : BaseApiController
    {
        [HttpGet]
        [Authorize(Roles = "Mudur,MudurYardimcisi,Ogretmen")]
        public async Task<IActionResult> GetAll()
        {
            var list = await service.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("bana-ozel")]
        public async Task<IActionResult> GetForCurrentUser()
        {
            var list = await service.GetForCurrentUserAsync(GetCurrentUserId(), GetCurrentRole());
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await service.GetByIdAsync(id);
            if (entity == null) return NotFound($"ID={id} olan duyuru bulunamadı.");
            return Ok(entity);
        }

        [HttpPost]
        [Authorize(Roles = "Mudur,MudurYardimcisi,Ogretmen")]
        public async Task<IActionResult> Create([FromBody] CreateDuyuruDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await service.AddAsync(dto, GetCurrentUserId(), GetCurrentPersonelId());
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Mudur,MudurYardimcisi,Ogretmen")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateDuyuruDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            bool isMudur = User.IsInRole("Mudur");
            var updated = await service.UpdateAsync(id, dto, GetCurrentUserId(), isMudur);
            if (updated == null) return NotFound($"ID={id} olan duyuru bulunamadı.");
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Mudur,MudurYardimcisi,Ogretmen")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isMudur = User.IsInRole("Mudur");
            var result = await service.DeleteAsync(id, GetCurrentUserId(), isMudur);
            if (!result) return NotFound($"ID={id} olan duyuru bulunamadı.");
            return NoContent();
        }
    }
}
