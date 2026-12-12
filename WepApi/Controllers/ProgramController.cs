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
    public class ProgramController(IProgramService service) : ControllerBase
    {
        [HttpGet("by-sinif/{sinifId:int}")]
        public async Task<ActionResult<ProgramDataDto>> GetProgramBySinifId(int sinifId)
        {
            if (sinifId <= 0) return BadRequest("Geçersiz Sınıf ID");

            var programData = await service.GetProgramBySinifIdAsync(sinifId);
            return Ok(programData);
        }

        [HttpGet("by-hoca/{hocaId:int}")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<ProgramDataDto>> GetProgramByHocaId(int hocaId)
        {
            if (hocaId <= 0) return BadRequest("Geçersiz Öğretmen ID");

            var programData = await service.GetProgramByHocaIdAsync(hocaId);
            return Ok(programData);
        }

        [HttpGet("by-sinif/{sinifId:int}/mufredat-kontrol")]
        [Authorize(Roles = "Ogretmen,MudurYardimcisi,Mudur")]
        public async Task<ActionResult<MufredatKontrolDto>> CheckMufredat(int sinifId)
        {
            var result = await service.CheckMufredatUygunlukAsync(sinifId);
            return Ok(result);
        }

        [HttpPost("by-sinif/{sinifId:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<ProgramDataDto>> ReplaceWeeklyProgram(int sinifId, [FromBody] UpdateAndCreateProgramDto program)
        {
            if (!ModelState.IsValid || sinifId <= 0 || program == null)
                return BadRequest(ModelState);

            var result = await service.ReplaceWeeklyProgramAsync(sinifId, program);
            return Ok(result);
        }

        [HttpPut("by-sinif/{sinifId:int}/day/{day}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<ProgramDataDto>> ReplaceDailyProgram(int sinifId, Days day, [FromBody] List<ProgramDto> dailyProgram)
        {
            if (!ModelState.IsValid || sinifId <= 0)
                return BadRequest(ModelState);

            var result = await service.ReplaceDailyProgramAsync(sinifId, day, dailyProgram);
            return Ok(result);
        }

        [HttpPut("{programId:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<ActionResult<ProgramDetailDto>> UpdateSingleProgram(int programId, [FromBody] UpdateSingleProgramDto updateDto)
        {
            if (!ModelState.IsValid || programId <= 0)
                return BadRequest(ModelState);

            var updatedProgram = await service.UpdateSingleProgramAsync(programId, updateDto);
            if (updatedProgram == null)
                return NotFound("Güncellenecek ders (program kaydı) bulunamadı.");

            return Ok(updatedProgram);
        }

        [HttpDelete("{programId:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> DeleteSingleProgram(int programId)
        {
            if (programId <= 0) return BadRequest("Geçersiz Program ID");

            var result = await service.DeleteSingleProgramAsync(programId);
            if (!result) return NotFound("Silinecek ders bulunamadı.");

            return NoContent();
        }

        [HttpDelete("by-sinif/{sinifId:int}")]
        [Authorize(Roles = "MudurYardimcisi,Mudur")]
        public async Task<IActionResult> DeleteAllProgramsBySinifId(int sinifId)
        {
            if (sinifId <= 0) return BadRequest("Geçersiz Sınıf ID");

            var result = await service.DeleteAllProgramsBySinifIdAsync(sinifId);
            if (!result) return BadRequest("Program silinirken bir hata oluştu.");

            return NoContent();
        }
    }
}
