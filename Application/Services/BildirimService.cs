using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class BildirimService(IBildirimRepo repo, IUserRepo userRepo, IMapper mapper) : IBildirimService
    {
        public async Task<List<BildirimDetailDto>> GetByUserIdAsync(int userId)
        {
            var list = await repo.GetByUserIdAsync(userId);
            return mapper.Map<List<BildirimDetailDto>>(list);
        }

        public async Task<List<BildirimDetailDto>> GetUnreadByUserIdAsync(int userId)
        {
            var list = await repo.GetUnreadByUserIdAsync(userId);
            return mapper.Map<List<BildirimDetailDto>>(list);
        }

        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await repo.GetUnreadCountAsync(userId);
        }

        public async Task<List<BildirimDetailDto>> SendManualAsync(CreateManuelBildirimDto dto, int gonderenUserId, int? gonderenPersonelId, Role gonderenRole)
        {
            var distinctIds = dto.OgrenciIds.Distinct().ToList();
            var users = await userRepo.GetByOgrenciIdsAsync(distinctIds);

            if (users.Count == 0)
                throw new InvalidOperationException("Bildirim gönderilecek geçerli öğrenci kullanıcısı bulunamadı.");

            var tip = gonderenRole == Role.Ogretmen
                ? BildirimTipi.OgretmenMesaji
                : BildirimTipi.MudurDuyurusu;

            var bildirimler = users.Select(u => new Bildirim
            {
                UserId = u.Id,
                GonderenUserId = gonderenUserId,
                GonderenPersonelId = gonderenPersonelId,
                Baslik = dto.Baslik,
                Mesaj = dto.Mesaj,
                Tip = tip,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await repo.AddRangeAsync(bildirimler);

            var gonderenUser = await userRepo.GetByIdAsync(gonderenUserId);
            foreach (var b in bildirimler)
            {
                b.GonderenUser = gonderenUser;
                b.GonderenPersonel = gonderenUser?.Personel;
            }

            return mapper.Map<List<BildirimDetailDto>>(bildirimler);
        }

        public async Task CreateSystemNotificationsAsync(List<(int UserId, string Baslik, string Mesaj, BildirimTipi Tip)> bildirimler)
        {
            if (bildirimler.Count == 0) return;

            var entities = bildirimler.Select(b => new Bildirim
            {
                UserId = b.UserId,
                GonderenUserId = null,
                GonderenPersonelId = null,
                Baslik = b.Baslik,
                Mesaj = b.Mesaj,
                Tip = b.Tip,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await repo.AddRangeAsync(entities);
        }

        public async Task<bool> MarkAsReadAsync(int id, int currentUserId)
        {
            var bildirim = await repo.GetByIdAsync(id);
            if (bildirim == null) return false;
            if (bildirim.UserId != currentUserId)
                throw new UnauthorizedAccessException("Yalnızca kendi bildirimlerinizi okundu olarak işaretleyebilirsiniz.");

            return await repo.MarkAsReadAsync(id);
        }

        public async Task<int> MarkAllAsReadAsync(int userId)
        {
            return await repo.MarkAllAsReadAsync(userId);
        }

        public async Task<bool> DeleteAsync(int id, int currentUserId, bool isMudur)
        {
            var bildirim = await repo.GetByIdAsync(id);
            if (bildirim == null) return false;
            if (bildirim.UserId != currentUserId && !isMudur)
                throw new UnauthorizedAccessException("Bu bildirimi silme yetkiniz yok.");

            return await repo.DeleteAsync(id);
        }
    }
}
