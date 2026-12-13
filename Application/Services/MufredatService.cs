using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Application.UpdateDto;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class MufredatService(
        IMufredatRepo repo,
        IAkademikYilRepo akademikYilRepo,
        IDersRepo dersRepo,
        IMapper mapper) : IMufredatService
    {
        public async Task<List<MufredatDetailDto>> GetAllAsync(int? akademikYilId = null, int? seviye = null, string? alan = null)
        {
            string? normalizedAlan = string.IsNullOrWhiteSpace(alan) ? null : alan.Trim();
            var list = await repo.GetAllAsync(akademikYilId, seviye, normalizedAlan);
            return mapper.Map<List<MufredatDetailDto>>(list);
        }

        public async Task<MufredatDetailDto?> GetByIdAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            return entity == null ? null : mapper.Map<MufredatDetailDto>(entity);
        }

        public async Task<MufredatDetailDto> AddAsync(CreateMufredatDto dto)
        {
            int akademikYilId = await ResolveAkademikYilIdAsync(dto.AkademikYilId);

            var ders = await dersRepo.GetDersByIdAsync(dto.DersId);
            if (ders == null)
                throw new InvalidOperationException($"ID={dto.DersId} olan ders bulunamadı.");

            string alan = string.IsNullOrWhiteSpace(dto.Alan) ? "Genel" : dto.Alan.Trim();

            var existing = await repo.GetByKeyAsync(akademikYilId, dto.Seviye, alan, dto.DersId);
            if (existing != null)
                throw new InvalidOperationException("Bu akademik yıl, seviye, alan ve ders için müfredat kaydı zaten mevcut.");

            var entity = new Mufredat
            {
                AkademikYilId = akademikYilId,
                Seviye = dto.Seviye,
                Alan = alan,
                DersId = dto.DersId,
                HaftalikSaat = dto.HaftalikSaat
            };

            var added = await repo.AddAsync(entity);
            var loaded = await repo.GetByIdAsync(added.Id);
            return mapper.Map<MufredatDetailDto>(loaded);
        }

        public async Task<MufredatDetailDto?> UpdateAsync(int id, UpdateMufredatDto dto)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return null;

            existing.HaftalikSaat = dto.HaftalikSaat;
            await repo.UpdateAsync(existing);

            var updated = await repo.GetByIdAsync(id);
            return mapper.Map<MufredatDetailDto>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await repo.DeleteAsync(id);
        }

        private async Task<int> ResolveAkademikYilIdAsync(int? akademikYilId)
        {
            if (akademikYilId.HasValue)
            {
                var yil = await akademikYilRepo.GetByIdAsync(akademikYilId.Value);
                if (yil == null)
                    throw new InvalidOperationException($"ID={akademikYilId.Value} olan akademik yıl bulunamadı.");
                return yil.Id;
            }

            var active = await akademikYilRepo.GetActiveAsync();
            if (active == null)
                throw new InvalidOperationException("Aktif bir akademik yıl bulunamadı.");
            return active.Id;
        }
    }
}

