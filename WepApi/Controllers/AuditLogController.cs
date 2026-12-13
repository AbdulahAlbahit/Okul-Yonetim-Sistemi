using Application.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WepApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "Mudur")]
    public class AuditLogController(IAuditLogService service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? entityAdi = null)
        {
            var result = await service.GetPagedAsync(page, pageSize, entityAdi);
            return Ok(result);
        }
    }
}
