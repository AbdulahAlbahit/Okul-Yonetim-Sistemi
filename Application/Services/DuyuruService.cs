using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class DuyuruService(IDuyuruRepo repo, ISinifRepo sinifRepo, IUserRepo userRepo, IMapper mapper) : IDuyuruService
    {
        public async Task<List<DuyuruDetailDto>> GetAllAsync()
        {
            var list = await repo.GetAllAsync();
            return mapper.Map<List<DuyuruDetailDto>>(list);
        }

        public async Task<DuyuruDetailDto> GetByIdAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null) return null;
            return mapper.Map<DuyuruDetailDto>(entity);
        }

        public async Task<List<DuyuruDetailDto>> GetForCurrentUserAsync(int currentUserId, Role currentRole)
        {
            var user = await userRepo.GetByIdAsync(currentUserId);
            int? sinifId = user?.Ogrenci?.Sinif_Id;

            var list = await repo.GetForUserAsync(currentRole, sinifId);
            return mapper.Map<List<DuyuruDetailDto>>(list);
        }

        public async Task<DuyuruDetailDto> AddAsync(CreateDuyuruDto dto, int yayinlayanUserId, int? yayinlayanPersonelId)
        {
            var sinifIds = dto.HedefSinifIds?.Distinct().ToList() ?? new List<int>();
            await ValidateSinifIdsAsync(sinifIds);

            var duyuru = new Duyuru
            {
                Baslik = dto.Baslik,
                Icerik = dto.Icerik,
                YayinTarihi = DateTime.UtcNow,
                GecerlilikTarihi = dto.GecerlilikTarihi,
                HedefRol = dto.HedefRol,
                YayinlayanUserId = yayinlayanUserId,
                YayinlayanPersonelId = yayinlayanPersonelId,
                HedefSiniflar = sinifIds.Select(sId => new DuyuruSinif { SinifId = sId }).ToList()
            };

            var added = await repo.AddAsync(duyuru);
            var full = await repo.GetByIdAsync(added.Id);
            return mapper.Map<DuyuruDetailDto>(full);
        }

        public async Task<DuyuruDetailDto> UpdateAsync(int id, CreateDuyuruDto dto, int currentUserId, bool isMudur)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return null;

            if (existing.YayinlayanUserId != currentUserId && !isMudur)
                throw new UnauthorizedAccessException("Yalnızca kendi yayınladığınız duyuruları güncelleyebilirsiniz.");

            var sinifIds = dto.HedefSinifIds?.Distinct().ToList() ?? new List<int>();
            await ValidateSinifIdsAsync(sinifIds);

            existing.Baslik = dto.Baslik;
            existing.Icerik = dto.Icerik;
            existing.GecerlilikTarihi = dto.GecerlilikTarihi;
            existing.HedefRol = dto.HedefRol;

            var updated = await repo.UpdateAsync(existing, sinifIds);
            var full = await repo.GetByIdAsync(updated.Id);
            return mapper.Map<DuyuruDetailDto>(full);
        }

        public async Task<bool> DeleteAsync(int id, int currentUserId, bool isMudur)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return false;

            if (existing.YayinlayanUserId != currentUserId && !isMudur)
                throw new UnauthorizedAccessException("Yalnızca kendi yayınladığınız duyuruları silebilirsiniz.");

            return await repo.DeleteAsync(id);
        }

        private async Task ValidateSinifIdsAsync(List<int> sinifIds)
        {
            if (sinifIds.Count == 0) return;

            var tumSiniflar = await sinifRepo.GetAllSinif();
            var gecerliIds = tumSiniflar.Select(s => s.Sinif_Id).ToHashSet();

            if (!sinifIds.All(id => gecerliIds.Contains(id)))
            {
                var eksikId = sinifIds.First(id => !gecerliIds.Contains(id));
                throw new InvalidOperationException($"ID={eksikId} olan sınıf bulunamadı.");
            }
        }
    }
}
