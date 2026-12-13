using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class UserRepo(AppDbContext context) : IUserRepo
    {
        public async Task<User> GetByGirisNoAsync(string girisNo)
        {
            return await context.Users
                .Include(u => u.Ogrenci)
                .Include(u => u.Personel)
                .FirstOrDefaultAsync(u => u.GirisNo == girisNo);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await context.Users
                .Include(u => u.Ogrenci)
                .Include(u => u.Personel)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User> GetByOgrenciIdAsync(int ogrenciId)
        {
            return await context.Users
                .Include(u => u.Ogrenci)
                .FirstOrDefaultAsync(u => u.Ogrenci_id == ogrenciId);
        }

        public async Task<User> GetByPersonelIdAsync(int personelId)
        {
            return await context.Users
                .Include(u => u.Personel)
                .FirstOrDefaultAsync(u => u.personel_id == personelId);
        }

        public async Task<List<User>> GetByOgrenciIdsAsync(List<int> ogrenciIds)
        {
            return await context.Users
                .Include(u => u.Ogrenci)
                .Where(u => u.Ogrenci_id.HasValue && ogrenciIds.Contains(u.Ogrenci_id.Value))
                .ToListAsync();
        }

        public async Task<User> AddAsync(User user)
        {
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<User> AddWithoutSaveAsync(User user)
        {
            await context.Users.AddAsync(user);
            return user;
        }

        public async Task<bool> GirisNoExistsAsync(string girisNo)
        {
            return await context.Users.AnyAsync(u => u.GirisNo == girisNo);
        }

        public async Task UpdateAsync(User user)
        {
            context.Users.Update(user);
            await context.SaveChangesAsync();
        }

        public async Task DeleteByOgrenciIdAsync(int ogrenciId)
        {
            await context.Users.Where(u => u.Ogrenci_id == ogrenciId).ExecuteDeleteAsync();
        }

        public async Task DeleteByPersonelIdAsync(int personelId)
        {
            await context.Users.Where(u => u.personel_id == personelId).ExecuteDeleteAsync();
        }
    }
}
