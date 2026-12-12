using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class VeliRepo(AppDbContext context) : IVeliRepo
    {
        public async Task<Veli> AddVeli(Veli veli)
        {
            context.Velis.Add(veli);
            await context.SaveChangesAsync();
            return veli;
        }

        public async Task<bool> DeleteVeli(int id)
        {
            var veli = await context.Velis.FirstOrDefaultAsync(a => a.Veli_Id == id);
            if (veli == null)
                return false;

            context.Velis.Remove(veli);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Veli>> GetAllVeliAsync()
        {
            return await context.Velis.AsNoTracking().ToListAsync();
        }

        public async Task<(List<Veli> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            var query = context.Velis.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(v =>
                    v.Name.Contains(term) ||
                    v.SecondName.Contains(term) ||
                    v.phone.Contains(term));
            }

            int totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(v => v.Name)
                .ThenBy(v => v.SecondName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Veli?> GetVeliById(int id)
        {
            return await context.Velis.AsNoTracking().FirstOrDefaultAsync(a => a.Veli_Id == id);
        }

        public async Task<Veli> UpdateVeli(Veli veli)
        {
            context.Velis.Update(veli);
            await context.SaveChangesAsync();
            return veli;
        }
    }
}
