using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IAuditLogRepo
    {
        Task AddAsync(AuditLog log);
        Task<(List<AuditLog> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? entityAdi = null);
    }
}

