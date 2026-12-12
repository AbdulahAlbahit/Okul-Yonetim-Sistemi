using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class AkademikYilRepo(AppDbContext context) : IAkademikYilRepo
    {
        public async Task<List<AkademikYil>> GetAllAsync()
        {
            return await context.AkademikYillar
                .Include(a => a.Donemler)
                .OrderByDescending(a => a.BaslangicTarihi)
                .ToListAsync();
        }

        public async Task<AkademikYil> GetByIdAsync(int id)
        {
            return await context.AkademikYillar
                .Include(a => a.Donemler)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<AkademikYil> GetActiveAsync()
        {
            return await context.AkademikYillar
                .Include(a => a.Donemler)
                .FirstOrDefaultAsync(a => a.IsActive);
        }

        public async Task<AkademikYil> AddAsync(AkademikYil akademikYil)
        {
            await context.AkademikYillar.AddAsync(akademikYil);
            await context.SaveChangesAsync();
            return akademikYil;
        }

        public async Task<AkademikYil> SetActiveAsync(int id)
        {
            var target = await context.AkademikYillar.FindAsync(id);
            if (target == null) return null;

            var aktifler = await context.AkademikYillar.Where(a => a.IsActive).ToListAsync();
            foreach (var a in aktifler)
                a.IsActive = false;

            target.IsActive = true;
            await context.SaveChangesAsync();
            return target;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await context.AkademikYillar.FindAsync(id);
            if (entity == null) return false;
            context.AkademikYillar.Remove(entity);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByAdAsync(string ad)
        {
            return await context.AkademikYillar.AnyAsync(a => a.Ad == ad);
        }
    }
}
