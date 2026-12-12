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
    public class SinifService(ISinifRepo repo, IAkademikYilRepo akademikYilRepo, IMapper mapper) : ISinifService
    {
        public async Task<IEnumerable<SinifDetailDto>> GetAllSinifsAsync()
        {
            var sinifs = await repo.GetAllSinif();
            return mapper.Map<IEnumerable<SinifDetailDto>>(sinifs);
        }

        public async Task<PagedResultDto<SinifDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 20 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await repo.GetPagedAsync(page, pageSize, search);
            return new PagedResultDto<SinifDetailDto>
            {
                Items = mapper.Map<List<SinifDetailDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<SinifDetailDto?> GetSinifByIdAsync(int id)
        {
            var sinif = await repo.GetSinifById(id);
            return sinif == null ? null : mapper.Map<SinifDetailDto>(sinif);
        }

        public async Task<SinifDetailDto?> GetSinifBySinifNoAsync(string sinifNo)
        {
            var sinif = await repo.GetSinifBySinifNo(sinifNo);
            return sinif == null ? null : mapper.Map<SinifDetailDto>(sinif);
        }

        public async Task<SinifDetailDto> AddSinifAsync(CreateAndUpdateSinifDto createDto)
        {
            int? akademikYilId = await ResolveAkademikYilIdAsync(createDto.AkademikYilId);
            string sube = createDto.Sube.Trim().ToUpperInvariant();
            string sinifNo = string.IsNullOrWhiteSpace(createDto.SinifNo)
                ? $"{createDto.Seviye}-{sube}"
                : createDto.SinifNo.Trim();

            if (await repo.ExistsInYearAsync(sinifNo, akademikYilId))
                throw new InvalidOperationException($"'{sinifNo}' sınıfı bu akademik yılda zaten mevcut.");

            var sinif = new Sinif
            {
                SinifNo = sinifNo,
                Seviye = createDto.Seviye,
                Sube = sube,
                Alan = string.IsNullOrWhiteSpace(createDto.Alan) ? "Genel" : createDto.Alan.Trim(),
                Kapasite = createDto.Kapasite,
                AkademikYilId = akademikYilId
            };

            var result = await repo.AddSinif(sinif);
            var loaded = await repo.GetSinifById(result.Sinif_Id);
            return mapper.Map<SinifDetailDto>(loaded);
        }

        public async Task<SinifDetailDto?> UpdateSinifAsync(int id, CreateAndUpdateSinifDto updateDto)
        {
            var existingSinif = await repo.GetSinifById(id);
            if (existingSinif == null) return null;

            int mevcutSayi = existingSinif.Ogrenciler?.Count ?? 0;
            if (updateDto.Kapasite < mevcutSayi)
                throw new InvalidOperationException($"Sınıf kapasitesi mevcut öğrenci sayısından ({mevcutSayi}) küçük olamaz.");

            int? akademikYilId = await ResolveAkademikYilIdAsync(updateDto.AkademikYilId ?? existingSinif.AkademikYilId);
            string sube = updateDto.Sube.Trim().ToUpperInvariant();
            string sinifNo = string.IsNullOrWhiteSpace(updateDto.SinifNo)
                ? $"{updateDto.Seviye}-{sube}"
                : updateDto.SinifNo.Trim();

            if (await repo.ExistsInYearAsync(sinifNo, akademikYilId, id))
                throw new InvalidOperationException($"'{sinifNo}' sınıfı bu akademik yılda zaten mevcut.");

            existingSinif.SinifNo = sinifNo;
            existingSinif.Seviye = updateDto.Seviye;
            existingSinif.Sube = sube;
            existingSinif.Alan = string.IsNullOrWhiteSpace(updateDto.Alan) ? "Genel" : updateDto.Alan.Trim();
            existingSinif.Kapasite = updateDto.Kapasite;
            existingSinif.AkademikYilId = akademikYilId;

            await repo.UpdateSinif(existingSinif);
            var loaded = await repo.GetSinifById(id);
            return mapper.Map<SinifDetailDto>(loaded);
        }

        public async Task<bool> DeleteSinifAsync(int id)
        {
            return await repo.DeleteSinif(id);
        }

        private async Task<int?> ResolveAkademikYilIdAsync(int? akademikYilId)
        {
            if (akademikYilId.HasValue)
            {
                var yil = await akademikYilRepo.GetByIdAsync(akademikYilId.Value);
                if (yil == null)
                    throw new InvalidOperationException($"ID={akademikYilId.Value} olan akademik yıl bulunamadı.");
                return yil.Id;
            }

            var active = await akademikYilRepo.GetActiveAsync();
            return active?.Id;
        }
    }
}
