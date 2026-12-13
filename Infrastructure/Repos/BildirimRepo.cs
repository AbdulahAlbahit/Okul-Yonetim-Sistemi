using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class BildirimRepo(AppDbContext context) : IBildirimRepo
    {
        public async Task<List<Bildirim>> GetByUserIdAsync(int userId)
        {
            return await context.Bildirimler
                .Include(b => b.GonderenPersonel)
                .Include(b => b.GonderenUser)
                .AsNoTracking()
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Bildirim>> GetUnreadByUserIdAsync(int userId)
        {
            return await context.Bildirimler
                .Include(b => b.GonderenPersonel)
                .Include(b => b.GonderenUser)
                .AsNoTracking()
                .Where(b => b.UserId == userId && !b.IsRead)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await context.Bildirimler
                .CountAsync(b => b.UserId == userId && !b.IsRead);
        }

        public async Task<Bildirim> GetByIdAsync(int id)
        {
            return await context.Bildirimler
                .Include(b => b.GonderenPersonel)
                .Include(b => b.GonderenUser)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Bildirim> AddAsync(Bildirim bildirim)
        {
            await context.Bildirimler.AddAsync(bildirim);
            await context.SaveChangesAsync();
            return bildirim;
        }

        public async Task AddRangeAsync(List<Bildirim> bildirimler)
        {
            await context.Bildirimler.AddRangeAsync(bildirimler);
            await context.SaveChangesAsync();
        }

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var entity = await context.Bildirimler.FindAsync(id);
            if (entity == null) return false;
            entity.IsRead = true;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<int> MarkAllAsReadAsync(int userId)
        {
            return await context.Bildirimler
                .Where(b => b.UserId == userId && !b.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.IsRead, true));
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await context.Bildirimler.FindAsync(id);
            if (entity == null) return false;
            context.Bildirimler.Remove(entity);
            await context.SaveChangesAsync();
            return true;
        }
    }
}
