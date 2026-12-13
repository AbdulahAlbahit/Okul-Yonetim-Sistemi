using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class OgrenciRepo(AppDbContext context) : IOgrenciRepo
    {
        public async Task<List<Ogrenci>> GetAllOgrenciAsync()
        {
            return await context.Ogrencis
                .Include(a => a.sinif)
                .Include(a => a.veli)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<(List<Ogrenci> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            var query = context.Ogrencis
                .Include(a => a.sinif)
                .Include(a => a.veli)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(o =>
                    o.Name.Contains(term) ||
                    o.SecondName.Contains(term) ||
                    o.Ogrenci_No.Contains(term));
            }

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(o => o.Name)
                .ThenBy(o => o.SecondName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Ogrenci?> GetOgrenciByIdAsync(int id)
        {
            return await context.Ogrencis
                .Include(a => a.sinif)
                .Include(a => a.veli)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Ogrenci?> GetOgrenciByNoAsync(string ogrenciNo)
        {
            return await context.Ogrencis
                .Include(a => a.sinif)
                .Include(a => a.veli)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Ogrenci_No == ogrenciNo);
        }

        public async Task<List<Ogrenci>> GetOgrencilerBySinifIdAsync(int sinifId)
        {
            return await context.Ogrencis
                .Include(a => a.sinif)
                .Include(a => a.veli)
                .Where(a => a.Sinif_Id == sinifId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Ogrenci>> GetOgrencilerByVeliIdAsync(int veliId)
        {
            return await context.Ogrencis
                .Include(a => a.sinif)
                .Include(a => a.veli)
                .Where(a => a.Veli_Id == veliId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> CountBySinifIdAsync(int sinifId, int? excludeOgrenciId = null)
        {
            var query = context.Ogrencis.Where(o => o.Sinif_Id == sinifId);
            if (excludeOgrenciId.HasValue)
                query = query.Where(o => o.Id != excludeOgrenciId.Value);

            return await query.CountAsync();
        }

        public async Task<bool> ExistsByNoAsync(string ogrenciNo, int? excludeId = null)
        {
            var query = context.Ogrencis.Where(o => o.Ogrenci_No == ogrenciNo);
            if (excludeId.HasValue)
                query = query.Where(o => o.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<Ogrenci> AddOgrenciAsync(Ogrenci ogrenci)
        {
            await context.Ogrencis.AddAsync(ogrenci);
            await context.SaveChangesAsync();
            return ogrenci;
        }

        public async Task<Ogrenci> AddWithoutSaveAsync(Ogrenci ogrenci)
        {
            await context.Ogrencis.AddAsync(ogrenci);
            return ogrenci;
        }

        public async Task<Ogrenci> UpdateOgrenciAsync(Ogrenci ogrenci)
        {
            context.Ogrencis.Update(ogrenci);
            await context.SaveChangesAsync();
            return ogrenci;
        }

        public Task<Ogrenci> UpdateWithoutSaveAsync(Ogrenci ogrenci)
        {
            context.Ogrencis.Update(ogrenci);
            return Task.FromResult(ogrenci);
        }

        public async Task<bool> DeleteOgrenciAsync(int id)
        {
            var ogrenci = await context.Ogrencis.FirstOrDefaultAsync(a => a.Id == id);
            if (ogrenci == null)
                return false;

            context.Ogrencis.Remove(ogrenci);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
