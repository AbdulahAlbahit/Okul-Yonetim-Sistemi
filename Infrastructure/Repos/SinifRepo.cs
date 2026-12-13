using Application.Services;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class SinifRepo(AppDbContext context) : ISinifRepo
    {
        public async Task<IEnumerable<Sinif>> GetAllSinif()
        {
            return await context.Sinifs
                .Include(s => s.AkademikYil)
                .Include(s => s.Ogrenciler)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<(List<Sinif> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            var query = context.Sinifs
                .Include(s => s.AkademikYil)
                .Include(s => s.Ogrenciler)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(s => s.SinifNo.Contains(term) || s.Alan.Contains(term));
            }

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(s => s.Seviye)
                .ThenBy(s => s.Sube)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Sinif?> GetSinifById(int id)
        {
            return await context.Sinifs
                .Include(s => s.AkademikYil)
                .Include(s => s.Ogrenciler)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Sinif_Id == id);
        }

        public async Task<(Sinif? Sinif, int MevcutOgrenciSayisi)> GetSinifWithStudentCountAsync(int id)
        {
            var result = await context.Sinifs
                .Where(s => s.Sinif_Id == id)
                .AsNoTracking()
                .Select(s => new
                {
                    Sinif = s,
                    MevcutOgrenciSayisi = s.Ogrenciler.Count()
                })
                .FirstOrDefaultAsync();

            return result == null
                ? (null, 0)
                : (result.Sinif, result.MevcutOgrenciSayisi);
        }

        public async Task<Sinif?> GetSinifBySinifNo(string sinifNo)
        {
            return await context.Sinifs
                .Include(s => s.AkademikYil)
                .Include(s => s.Ogrenciler)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.SinifNo == sinifNo);
        }

        public async Task<bool> ExistsInYearAsync(string sinifNo, int? akademikYilId, int? excludeId = null)
        {
            var query = context.Sinifs.Where(s => s.SinifNo == sinifNo && s.AkademikYilId == akademikYilId);
            if (excludeId.HasValue)
                query = query.Where(s => s.Sinif_Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<Sinif> AddSinif(Sinif sinif)
        {
            await context.Sinifs.AddAsync(sinif);
            await context.SaveChangesAsync();
            return sinif;
        }

        public async Task<Sinif> UpdateSinif(Sinif sinif)
        {
            context.Sinifs.Update(sinif);
            await context.SaveChangesAsync();
            return sinif;
        }

        public async Task<bool> DeleteSinif(int id)
        {
            var sinif = await context.Sinifs.FirstOrDefaultAsync(a => a.Sinif_Id == id);
            if (sinif == null)
                return false;

            context.Sinifs.Remove(sinif);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
