using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class OgrenciKayitRepo(AppDbContext context) : IOgrenciKayitRepo
    {
        public async Task<List<OgrenciKayit>> GetByOgrenciIdAsync(int ogrenciId)
        {
            return await context.OgrenciKayitlar
                .Include(ok => ok.Sinif)
                .Include(ok => ok.AkademikYil)
                .Where(ok => ok.OgrenciId == ogrenciId)
                .OrderByDescending(ok => ok.KayitTarihi)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<OgrenciKayit?> GetByOgrenciAndYilAsync(int ogrenciId, int akademikYilId)
        {
            return await context.OgrenciKayitlar
                .FirstOrDefaultAsync(ok => ok.OgrenciId == ogrenciId && ok.AkademikYilId == akademikYilId);
        }

        public async Task<OgrenciKayit> AddAsync(OgrenciKayit kayit)
        {
            await context.OgrenciKayitlar.AddAsync(kayit);
            await context.SaveChangesAsync();
            return kayit;
        }

        public async Task<OgrenciKayit> AddWithoutSaveAsync(OgrenciKayit kayit)
        {
            await context.OgrenciKayitlar.AddAsync(kayit);
            return kayit;
        }

        public async Task UpdateAsync(OgrenciKayit kayit)
        {
            context.OgrenciKayitlar.Update(kayit);
            await context.SaveChangesAsync();
        }

        public Task UpdateWithoutSaveAsync(OgrenciKayit kayit)
        {
            context.OgrenciKayitlar.Update(kayit);
            return Task.CompletedTask;
        }

        public async Task DeactivateAllForOgrenciAsync(int ogrenciId)
        {
            await context.OgrenciKayitlar
                .Where(ok => ok.OgrenciId == ogrenciId && ok.AktifMi)
                .ExecuteUpdateAsync(s => s.SetProperty(ok => ok.AktifMi, false));
        }
    }
}

