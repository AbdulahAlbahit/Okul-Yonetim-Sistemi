using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IBildirimRepo
    {
        Task<List<Bildirim>> GetByUserIdAsync(int userId);
        Task<List<Bildirim>> GetUnreadByUserIdAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task<Bildirim> GetByIdAsync(int id);
        Task<Bildirim> AddAsync(Bildirim bildirim);
        Task AddRangeAsync(List<Bildirim> bildirimler);
        Task<bool> MarkAsReadAsync(int id);
        Task<int> MarkAllAsReadAsync(int userId);
        Task<bool> DeleteAsync(int id);
    }
}
