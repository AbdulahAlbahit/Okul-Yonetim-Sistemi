using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class DersAtamaRepo(AppDbContext context) : IDersAtamaRepo
    {
        public async Task<List<DersAtama>> GetAllAsync(int? akademikYilId = null)
        {
            var query = context.DersAtamalar
                .Include(da => da.Personel)
                .Include(da => da.Ders)
                .Include(da => da.Sinif)
                .Include(da => da.AkademikYil)
                .AsNoTracking()
                .AsQueryable();

            if (akademikYilId.HasValue)
                query = query.Where(da => da.AkademikYilId == akademikYilId.Value);

            return await query.ToListAsync();
        }

        public async Task<DersAtama?> GetByIdAsync(int id)
        {
            return await context.DersAtamalar
                .Include(da => da.Personel)
                .Include(da => da.Ders)
                .Include(da => da.Sinif)
                .Include(da => da.AkademikYil)
                .AsNoTracking()
                .FirstOrDefaultAsync(da => da.Id == id);
        }

        public async Task<List<DersAtama>> GetBySinifIdAsync(int sinifId, int? akademikYilId = null)
        {
            var query = context.DersAtamalar
                .Include(da => da.Personel)
                .Include(da => da.Ders)
                .Include(da => da.Sinif)
                .Include(da => da.AkademikYil)
                .Where(da => da.SinifId == sinifId)
                .AsNoTracking();

            if (akademikYilId.HasValue)
                query = query.Where(da => da.AkademikYilId == akademikYilId.Value);

            return await query.ToListAsync();
        }

        public async Task<List<DersAtama>> GetByPersonelIdAsync(int personelId, int? akademikYilId = null)
        {
            var query = context.DersAtamalar
                .Include(da => da.Personel)
                .Include(da => da.Ders)
                .Include(da => da.Sinif)
                .Include(da => da.AkademikYil)
                .Where(da => da.PersonelId == personelId)
                .AsNoTracking();

            if (akademikYilId.HasValue)
                query = query.Where(da => da.AkademikYilId == akademikYilId.Value);

            return await query.ToListAsync();
        }

        public async Task<DersAtama?> GetBySinifDersYilAsync(int sinifId, int dersId, int akademikYilId)
        {
            return await context.DersAtamalar
                .Include(da => da.Personel)
                .Include(da => da.Ders)
                .Include(da => da.Sinif)
                .Include(da => da.AkademikYil)
                .AsNoTracking()
                .FirstOrDefaultAsync(da =>
                    da.SinifId == sinifId &&
                    da.DersId == dersId &&
                    da.AkademikYilId == akademikYilId);
        }

        public async Task<DersAtama> AddAsync(DersAtama atama)
        {
            await context.DersAtamalar.AddAsync(atama);
            await context.SaveChangesAsync();
            return atama;
        }

        public async Task<DersAtama> UpdateAsync(DersAtama atama)
        {
            context.DersAtamalar.Update(atama);
            await context.SaveChangesAsync();
            return atama;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await context.DersAtamalar.FirstOrDefaultAsync(da => da.Id == id);
            if (existing == null) return false;

            context.DersAtamalar.Remove(existing);
            await context.SaveChangesAsync();
            return true;
        }
    }
}

