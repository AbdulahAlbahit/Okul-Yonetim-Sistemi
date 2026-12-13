using Application.DetailDto;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IAuditLogService
    {
        Task LogAsync(int? userId, string? girisNo, string islem, string entityAdi, string? entityId = null, string? detay = null);
        Task<PagedResultDto<AuditLogDetailDto>> GetPagedAsync(int page, int pageSize, string? entityAdi = null);
    }
}

