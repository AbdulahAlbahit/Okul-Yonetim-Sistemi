using Application.CreationDto;
using Application.DetailDto;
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
    public class AkademikYilController(IAkademikYilService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await service.GetAllAsync();
            return Ok(list);
        }

        [HttpGet("aktif")]
        public async Task<IActionResult> GetActive()
        {
            var entity = await service.GetActiveAsync();
            if (entity == null)
                return NotFound("Aktif bir akademik yıl bulunamadı.");
            return Ok(entity);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await service.GetByIdAsync(id);
            if (entity == null)
                return NotFound($"ID={id} olan akademik yıl bulunamadı.");
            return Ok(entity);
        }

        [HttpPost]
        [Authorize(Roles = "Mudur")]
        public async Task<IActionResult> Create([FromBody] CreateAkademikYilDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await service.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPatch("{id:int}/aktif-yap")]
        [Authorize(Roles = "Mudur")]
        public async Task<IActionResult> SetActive(int id)
        {
            var result = await service.SetActiveAsync(id);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Mudur")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteAsync(id);
            if (!result) return NotFound($"ID={id} olan akademik yıl bulunamadı.");
            return NoContent();
        }
    }
}
