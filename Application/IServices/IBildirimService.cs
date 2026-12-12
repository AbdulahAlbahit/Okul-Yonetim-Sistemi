using Application.CreationDto;
using Application.DetailDto;
using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IBildirimService
    {
        Task<List<BildirimDetailDto>> GetByUserIdAsync(int userId);
        Task<List<BildirimDetailDto>> GetUnreadByUserIdAsync(int userId);
        Task<int> GetUnreadCountAsync(int userId);
        Task<List<BildirimDetailDto>> SendManualAsync(CreateManuelBildirimDto dto, int gonderenUserId, int? gonderenPersonelId, Role gonderenRole);
        Task CreateSystemNotificationsAsync(List<(int UserId, string Baslik, string Mesaj, BildirimTipi Tip)> bildirimler);
        Task<bool> MarkAsReadAsync(int id, int currentUserId);
        Task<int> MarkAllAsReadAsync(int userId);
        Task<bool> DeleteAsync(int id, int currentUserId, bool isMudur);
    }
}
