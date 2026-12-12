using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class DevamsizlikRepo(AppDbContext context) : IDevamsizlikRepo
    {
        public async Task<Devamsizlik> GetByIdAsync(int id)
        {
            return await context.Devamsizliklar
                .Include(d => d.Ogrenci)
                .Include(d => d.Donem)
                .Include(d => d.Ders)
                .Include(d => d.KaydedenPersonel)
                .Include(d => d.KaydedenUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<Devamsizlik>> GetByIdsAsync(List<int> ids)
        {
            return await context.Devamsizliklar
                .Include(d => d.Ogrenci)
                .Include(d => d.Donem)
                .Include(d => d.Ders)
                .Include(d => d.KaydedenPersonel)
                .Include(d => d.KaydedenUser)
                .AsNoTracking()
                .Where(d => ids.Contains(d.Id))
                .ToListAsync();
        }

        public async Task<List<Devamsizlik>> GetByOgrenciIdAsync(int ogrenciId, int? donemId = null)
        {
            var query = context.Devamsizliklar
                .Include(d => d.Ogrenci)
                .Include(d => d.Donem)
                .Include(d => d.Ders)
                .Include(d => d.KaydedenPersonel)
                .Include(d => d.KaydedenUser)
                .AsNoTracking()
                .Where(d => d.OgrenciId == ogrenciId);

            if (donemId.HasValue)
                query = query.Where(d => d.DonemId == donemId.Value);

            return await query
                .OrderByDescending(d => d.Tarih)
                .ToListAsync();
        }

        public async Task<List<Devamsizlik>> GetBySinifAndTarihAsync(int sinifId, DateOnly tarih)
        {
            return await context.Devamsizliklar
                .Include(d => d.Ogrenci)
                .Include(d => d.Donem)
                .Include(d => d.Ders)
                .Include(d => d.KaydedenPersonel)
                .Include(d => d.KaydedenUser)
                .AsNoTracking()
                .Where(d => d.Ogrenci.Sinif_Id == sinifId && d.Tarih == tarih)
                .OrderBy(d => d.Ogrenci.Ogrenci_No)
                .ToListAsync();
        }

        public async Task<float> GetToplamOzursuzGunAsync(int ogrenciId, int donemId)
        {
            return await context.Devamsizliklar
                .Where(d => d.OgrenciId == ogrenciId && d.DonemId == donemId && d.Tur == DevamsizlikTuru.Ozursuz)
                .SumAsync(d => (float?)d.GunKarsiligi) ?? 0f;
        }

        public async Task<Dictionary<int, float>> GetToplamOzursuzGunlerAsync(List<int> ogrenciIds, int donemId)
        {
            return await context.Devamsizliklar
                .Where(d => ogrenciIds.Contains(d.OgrenciId) && d.DonemId == donemId && d.Tur == DevamsizlikTuru.Ozursuz)
                .GroupBy(d => d.OgrenciId)
                .Select(g => new { OgrenciId = g.Key, Toplam = g.Sum(x => x.GunKarsiligi) })
                .ToDictionaryAsync(x => x.OgrenciId, x => x.Toplam);
        }

        public async Task<Devamsizlik> AddAsync(Devamsizlik devamsizlik)
        {
            await context.Devamsizliklar.AddAsync(devamsizlik);
            await context.SaveChangesAsync();
            return devamsizlik;
        }

        public async Task AddRangeAsync(List<Devamsizlik> devamsizliklar)
        {
            await context.Devamsizliklar.AddRangeAsync(devamsizliklar);
            await context.SaveChangesAsync();
        }

        public async Task<Devamsizlik> UpdateAsync(Devamsizlik devamsizlik)
        {
            var existing = await context.Devamsizliklar.FindAsync(devamsizlik.Id);
            if (existing == null) return null;

            existing.Tur = devamsizlik.Tur;
            existing.Aciklama = devamsizlik.Aciklama;
            await context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await context.Devamsizliklar.FindAsync(id);
            if (entity == null) return false;
            context.Devamsizliklar.Remove(entity);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
