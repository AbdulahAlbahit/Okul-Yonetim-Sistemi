using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class DuyuruRepo(AppDbContext context) : IDuyuruRepo
    {
        public async Task<List<Duyuru>> GetAllAsync()
        {
            return await context.Duyurular
                .Include(d => d.YayinlayanPersonel)
                .Include(d => d.YayinlayanUser)
                .Include(d => d.HedefSiniflar)
                    .ThenInclude(ds => ds.Sinif)
                .AsNoTracking()
                .OrderByDescending(d => d.YayinTarihi)
                .ToListAsync();
        }

        public async Task<Duyuru> GetByIdAsync(int id)
        {
            return await context.Duyurular
                .Include(d => d.YayinlayanPersonel)
                .Include(d => d.YayinlayanUser)
                .Include(d => d.HedefSiniflar)
                    .ThenInclude(ds => ds.Sinif)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<Duyuru>> GetForUserAsync(Role role, int? sinifId)
        {
            var now = DateTime.UtcNow;

            return await context.Duyurular
                .Include(d => d.YayinlayanPersonel)
                .Include(d => d.YayinlayanUser)
                .Include(d => d.HedefSiniflar)
                    .ThenInclude(ds => ds.Sinif)
                .AsNoTracking()
                .Where(d =>
                    (d.GecerlilikTarihi == null || d.GecerlilikTarihi >= now) &&
                    (d.HedefRol == null || d.HedefRol == role) &&
                    (!d.HedefSiniflar.Any() || (sinifId.HasValue && d.HedefSiniflar.Any(ds => ds.SinifId == sinifId.Value))))
                .OrderByDescending(d => d.YayinTarihi)
                .ToListAsync();
        }

        public async Task<Duyuru> AddAsync(Duyuru duyuru)
        {
            await context.Duyurular.AddAsync(duyuru);
            await context.SaveChangesAsync();
            return duyuru;
        }

        public async Task<Duyuru> UpdateAsync(Duyuru duyuru, List<int> yeniSinifIds)
        {
            var existing = await context.Duyurular.FindAsync(duyuru.Id);
            if (existing == null) return null;

            existing.Baslik = duyuru.Baslik;
            existing.Icerik = duyuru.Icerik;
            existing.GecerlilikTarihi = duyuru.GecerlilikTarihi;
            existing.HedefRol = duyuru.HedefRol;

            var mevcutSiniflar = await context.DuyuruSiniflar
                .Where(ds => ds.DuyuruId == duyuru.Id)
                .ToListAsync();

            if (mevcutSiniflar.Count > 0)
                context.DuyuruSiniflar.RemoveRange(mevcutSiniflar);

            if (yeniSinifIds.Count > 0)
            {
                var yeniSiniflar = yeniSinifIds.Select(sinifId => new DuyuruSinif
                {
                    DuyuruId = duyuru.Id,
                    SinifId = sinifId
                }).ToList();

                await context.DuyuruSiniflar.AddRangeAsync(yeniSiniflar);
            }

            await context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await context.Duyurular.FindAsync(id);
            if (entity == null) return false;

            var bagliSiniflar = await context.DuyuruSiniflar
                .Where(ds => ds.DuyuruId == id)
                .ToListAsync();
            context.DuyuruSiniflar.RemoveRange(bagliSiniflar);

            context.Duyurular.Remove(entity);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
