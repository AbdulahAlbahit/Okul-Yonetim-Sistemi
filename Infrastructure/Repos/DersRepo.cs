using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    internal class DersRepo(AppDbContext context) : IDersRepo
    {
        public async Task<Ders> AddDersAsync(Ders ders)
        {
            context.Derss.Add(ders);
            await context.SaveChangesAsync();
            return ders;
        }

        public async Task<bool> DeleteDersAsync(int id)
        {
            var ders = await context.Derss.FirstOrDefaultAsync(a => a.Ders_Id == id);
            if (ders == null)
                return false;

            context.Derss.Remove(ders);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Ders>> GetAllDersAsync()
        {
            return await context.Derss.Include(a => a.Personels).AsNoTracking().ToListAsync();
        }

        public async Task<(List<Ders> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            var query = context.Derss.Include(a => a.Personels).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(d => d.DersAdi.Contains(term));
            }

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(d => d.DersAdi)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Ders?> GetDersByIdAsync(int id)
        {
            return await context.Derss.Include(a => a.Personels).AsNoTracking().FirstOrDefaultAsync(a => a.Ders_Id == id);
        }

        public async Task<Ders?> GetDersByName(string name)
        {
            return await context.Derss.Include(a => a.Personels).AsNoTracking().FirstOrDefaultAsync(a => a.DersAdi == name);
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            var normalized = name.Trim().ToLower();
            var query = context.Derss.Where(d => d.DersAdi.ToLower() == normalized);
            if (excludeId.HasValue)
                query = query.Where(d => d.Ders_Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<List<Ders>> GetDerslerByIdsAsync(List<int> id)
        {
            return await context.Derss.Where(a => id.Contains(a.Ders_Id)).AsNoTracking().ToListAsync();
        }

        public async Task UpdateDersAsync(Ders ders)
        {
            context.Derss.Update(ders);
            await context.SaveChangesAsync();
        }
    }
}
