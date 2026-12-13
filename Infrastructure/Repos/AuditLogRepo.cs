using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class AuditLogRepo(AppDbContext context) : IAuditLogRepo
    {
        public async Task AddAsync(AuditLog log)
        {
            await context.AuditLogs.AddAsync(log);
            await context.SaveChangesAsync();
        }

        public async Task<(List<AuditLog> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? entityAdi = null)
        {
            var query = context.AuditLogs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(entityAdi))
                query = query.Where(a => a.EntityAdi == entityAdi);

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(a => a.Tarih)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}

