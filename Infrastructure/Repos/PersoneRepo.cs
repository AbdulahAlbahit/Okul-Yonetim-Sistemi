using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    internal class PersoneRepo(AppDbContext context) : IPersonelRepo
    {
        public async Task<Personel> AddPersonel(Personel personel)
        {
            context.Add(personel);
            await context.SaveChangesAsync();
            return personel;
        }

        public async Task<List<Personel>> GetAllPersonelsAsync()
        {
            return await context.Personels
                .Include(p => p.Ders)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<(List<Personel> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            var query = context.Personels
                .Include(p => p.Ders)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.Name.Contains(term) || (p.UzmanAlani != null && p.UzmanAlani.Contains(term)));
            }

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Personel?> GetPersonelByIdAsync(int id)
        {
            return await context.Personels
                .Include(p => p.Ders)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.PerId == id);
        }

        public async Task UpdatePersonel(Personel personel)
        {
            context.Update(personel);
            await context.SaveChangesAsync();
        }

        public async Task<bool> DeletePersonelById(int Id)
        {
            var personel = await context.Personels.FirstOrDefaultAsync(a => a.PerId == Id);
            if (personel == null)
                return false;

            context.Personels.Remove(personel);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Personel>> GetHocaByDersId(int dersId)
        {
            return await context.Personels
                .Where(a => a.DersId == dersId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Personel>> GetHocalarByDersIdAsync(List<int> dersId)
        {
            return await context.Personels
                .Where(a => a.DersId.HasValue && dersId.Contains(a.DersId.Value))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> ExistsByTcAsync(string tc, int? excludeId = null)
        {
            var query = context.Personels.Where(p => p.TC == tc);
            if (excludeId.HasValue)
                query = query.Where(p => p.PerId != excludeId.Value);

            return await query.AnyAsync();
        }
    }
}
