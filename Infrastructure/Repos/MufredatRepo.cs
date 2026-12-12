using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class MufredatRepo(AppDbContext context) : IMufredatRepo
    {
        public async Task<List<Mufredat>> GetAllAsync(int? akademikYilId = null, int? seviye = null, string? alan = null)
        {
            var query = context.Mufredatlar
                .Include(m => m.AkademikYil)
                .Include(m => m.Ders)
                .AsNoTracking()
                .AsQueryable();

            if (akademikYilId.HasValue)
                query = query.Where(m => m.AkademikYilId == akademikYilId.Value);

            if (seviye.HasValue)
                query = query.Where(m => m.Seviye == seviye.Value);

            if (!string.IsNullOrWhiteSpace(alan))
                query = query.Where(m => m.Alan == alan);

            return await query.OrderBy(m => m.Seviye).ThenBy(m => m.Ders.DersAdi).ToListAsync();
        }

        public async Task<Mufredat?> GetByIdAsync(int id)
        {
            return await context.Mufredatlar
                .Include(m => m.AkademikYil)
                .Include(m => m.Ders)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Mufredat?> GetByKeyAsync(int akademikYilId, int seviye, string alan, int dersId)
        {
            return await context.Mufredatlar
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.AkademikYilId == akademikYilId &&
                    m.Seviye == seviye &&
                    m.Alan == alan &&
                    m.DersId == dersId);
        }

        public async Task<Mufredat> AddAsync(Mufredat mufredat)
        {
            await context.Mufredatlar.AddAsync(mufredat);
            await context.SaveChangesAsync();
            return mufredat;
        }

        public async Task<Mufredat> UpdateAsync(Mufredat mufredat)
        {
            context.Mufredatlar.Update(mufredat);
            await context.SaveChangesAsync();
            return mufredat;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await context.Mufredatlar.FirstOrDefaultAsync(m => m.Id == id);
            if (existing == null) return false;

            context.Mufredatlar.Remove(existing);
            await context.SaveChangesAsync();
            return true;
        }
    }
}

