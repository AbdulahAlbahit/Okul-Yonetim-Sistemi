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
    public class DersAtamaService(
        IDersAtamaRepo repo,
        IPersonelRepo personelRepo,
        IDersRepo dersRepo,
        ISinifRepo sinifRepo,
        IAkademikYilRepo akademikYilRepo,
        IMapper mapper) : IDersAtamaService
    {
        public async Task<List<DersAtamaDetailDto>> GetAllAsync(int? akademikYilId = null)
        {
            var list = await repo.GetAllAsync(akademikYilId);
            return mapper.Map<List<DersAtamaDetailDto>>(list);
        }

        public async Task<DersAtamaDetailDto?> GetByIdAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            return entity == null ? null : mapper.Map<DersAtamaDetailDto>(entity);
        }

        public async Task<List<DersAtamaDetailDto>> GetBySinifIdAsync(int sinifId, int? akademikYilId = null)
        {
            var list = await repo.GetBySinifIdAsync(sinifId, akademikYilId);
            return mapper.Map<List<DersAtamaDetailDto>>(list);
        }

        public async Task<List<DersAtamaDetailDto>> GetByPersonelIdAsync(int personelId, int? akademikYilId = null)
        {
            var list = await repo.GetByPersonelIdAsync(personelId, akademikYilId);
            return mapper.Map<List<DersAtamaDetailDto>>(list);
        }

        public async Task<DersAtamaDetailDto> AddAsync(CreateDersAtamaDto dto)
        {
            int akademikYilId = await ResolveAkademikYilIdAsync(dto.AkademikYilId);

            var personel = await personelRepo.GetPersonelByIdAsync(dto.PersonelId);
            if (personel == null)
                throw new InvalidOperationException($"ID={dto.PersonelId} olan personel bulunamadı.");

            if (personel.jobTitle != JobTitle.Ogretmen)
                throw new InvalidOperationException("Yalnızca öğretmen unvanına sahip personele ders atanabilir.");

            if (personel.DersId.HasValue && personel.DersId.Value != dto.DersId)
                throw new InvalidOperationException("Öğretmenin branşı seçilen ders ile uyuşmuyor.");

            var ders = await dersRepo.GetDersByIdAsync(dto.DersId);
            if (ders == null)
                throw new InvalidOperationException($"ID={dto.DersId} olan ders bulunamadı.");

            var sinif = await sinifRepo.GetSinifById(dto.SinifId);
            if (sinif == null)
                throw new InvalidOperationException($"ID={dto.SinifId} olan sınıf bulunamadı.");

            var existing = await repo.GetBySinifDersYilAsync(dto.SinifId, dto.DersId, akademikYilId);
            if (existing != null)
                throw new InvalidOperationException("Bu sınıf ve ders için bu akademik yılda zaten bir öğretmen ataması mevcut.");

            var entity = new DersAtama
            {
                PersonelId = dto.PersonelId,
                DersId = dto.DersId,
                SinifId = dto.SinifId,
                AkademikYilId = akademikYilId
            };

            var added = await repo.AddAsync(entity);
            var loaded = await repo.GetByIdAsync(added.Id);
            return mapper.Map<DersAtamaDetailDto>(loaded);
        }

        public async Task<DersAtamaDetailDto?> UpdateAsync(int id, UpdateDersAtamaDto dto)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return null;

            var personel = await personelRepo.GetPersonelByIdAsync(dto.PersonelId);
            if (personel == null)
                throw new InvalidOperationException($"ID={dto.PersonelId} olan personel bulunamadı.");

            if (personel.jobTitle != JobTitle.Ogretmen)
                throw new InvalidOperationException("Yalnızca öğretmen unvanına sahip personele ders atanabilir.");

            if (personel.DersId.HasValue && personel.DersId.Value != existing.DersId)
                throw new InvalidOperationException("Öğretmenin branşı bu ders ataması ile uyuşmuyor.");

            existing.PersonelId = dto.PersonelId;
            await repo.UpdateAsync(existing);

            var updated = await repo.GetByIdAsync(id);
            return mapper.Map<DersAtamaDetailDto>(updated);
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

