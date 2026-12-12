using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class DonemRepo(AppDbContext context) : IDonemRepo
    {
        public async Task<List<Donem>> GetAllAsync()
        {
            return await context.Donemler
                .Include(d => d.AkademikYil)
                .OrderByDescending(d => d.BaslangicTarihi)
                .ToListAsync();
        }

        public async Task<List<Donem>> GetByAkademikYilIdAsync(int akademikYilId)
        {
            return await context.Donemler
                .Include(d => d.AkademikYil)
                .Where(d => d.AkademikYilId == akademikYilId)
                .OrderBy(d => d.BaslangicTarihi)
                .ToListAsync();
        }

        public async Task<Donem> GetByIdAsync(int id)
        {
            return await context.Donemler
                .Include(d => d.AkademikYil)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Donem> GetActiveAsync()
        {
            return await context.Donemler
                .Include(d => d.AkademikYil)
                .FirstOrDefaultAsync(d => d.IsActive);
        }

        public async Task<Donem> AddAsync(Donem donem)
        {
            await context.Donemler.AddAsync(donem);
            await context.SaveChangesAsync();
            return donem;
        }

        public async Task<Donem> SetActiveAsync(int id)
        {
            var target = await context.Donemler.FindAsync(id);
            if (target == null) return null;

            var aktifler = await context.Donemler.Where(d => d.IsActive).ToListAsync();
            foreach (var d in aktifler)
                d.IsActive = false;

            target.IsActive = true;
            await context.SaveChangesAsync();
            return target;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await context.Donemler.FindAsync(id);
            if (entity == null) return false;
            context.Donemler.Remove(entity);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
