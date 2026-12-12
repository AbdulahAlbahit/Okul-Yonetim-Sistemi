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
    public class SinavService(
        ISinavRepo repo,
        IPersonelRepo personelRepo,
        IDersRepo dersRepo,
        ISinifRepo sinifRepo,
        IDonemRepo donemRepo,
        IDersAtamaRepo dersAtamaRepo,
        IMapper mapper) : ISinavService
    {
        public async Task<List<SinavDetailDto>> GetAllSinavAsync()
        {
            var sinavlar = await repo.GetAllSinavAsync();
            return mapper.Map<List<SinavDetailDto>>(sinavlar);
        }

        public async Task<SinavDetailDto?> GetSinavByIdAsync(int id)
        {
            var sinav = await repo.GetSinavByIdAsync(id);
            return sinav == null ? null : mapper.Map<SinavDetailDto>(sinav);
        }

        public async Task<List<SinavDetailDto>> GetSinavlarByDersIdAsync(int dersId)
        {
            var sinavlar = await repo.GetSinavlarByDersIdAsync(dersId);
            return mapper.Map<List<SinavDetailDto>>(sinavlar);
        }

        public async Task<List<SinavDetailDto>> GetSinavlarByHocaIdAsync(int hocaId)
        {
            var sinavlar = await repo.GetSinavlarByHocaIdAsync(hocaId);
            return mapper.Map<List<SinavDetailDto>>(sinavlar);
        }

        public async Task<SinavDetailDto> AddSinavAsync(CreateSinavDto createDto, int loggedInPersonelId)
        {
            if (createDto.Hoca_Id != loggedInPersonelId)
                throw new UnauthorizedAccessException("Yalnızca kendi adınıza sınav oluşturabilirsiniz.");

            var (donem, atama) = await ValidateExamAssignmentAsync(
                loggedInPersonelId, createDto.Ders_Id, createDto.Sinif_Id, createDto.DonemId);

            var sinav = new Sinav
            {
                SinavType = createDto.SinavType,
                SinavTarihi = createDto.SinavTarihi,
                Ders_Id = createDto.Ders_Id,
                Hoca_Id = loggedInPersonelId,
                Sinif_Id = createDto.Sinif_Id,
                DonemId = donem.Id,
                DersAtamaId = atama.Id
            };

            var result = await repo.AddSinavAsync(sinav);
            var savedSinav = await repo.GetSinavByIdAsync(result.Sinav_Id);
            return mapper.Map<SinavDetailDto>(savedSinav);
        }

        public async Task<SinavDetailDto?> UpdateSinavAsync(int id, UpdateSinavDto updateDto, int loggedInPersonelId)
        {
            var existing = await repo.GetSinavByIdAsync(id);
            if (existing == null) return null;

            if (existing.Hoca_Id != loggedInPersonelId)
                throw new UnauthorizedAccessException("Sadece kendi sınavlarınızı güncelleyebilirsiniz.");

            var (donem, atama) = await ValidateExamAssignmentAsync(
                loggedInPersonelId, updateDto.Ders_Id, updateDto.Sinif_Id, updateDto.DonemId ?? existing.DonemId);

            existing.SinavType = updateDto.SinavType;
            existing.SinavTarihi = updateDto.SinavTarihi;
            existing.Ders_Id = updateDto.Ders_Id;
            existing.Sinif_Id = updateDto.Sinif_Id;
            existing.DonemId = donem.Id;
            existing.DersAtamaId = atama.Id;
            existing.ders = null!;
            existing.personel = null!;
            existing.Sinif = null!;
            existing.Donem = null!;
            existing.DersAtama = null!;

            await repo.UpdateSinavAsync(existing);

            var savedSinav = await repo.GetSinavByIdAsync(id);
            return mapper.Map<SinavDetailDto>(savedSinav);
        }

        public async Task<bool> DeleteSinavAsync(int id, int loggedInPersonelId)
        {
            var existing = await repo.GetSinavByIdAsync(id);
            if (existing == null) return false;

            if (existing.Hoca_Id != loggedInPersonelId)
                throw new UnauthorizedAccessException("Sadece kendi sınavlarınızı silebilirsiniz.");

            return await repo.DeleteSinavAsync(id);
        }

        private async Task<(Donem Donem, DersAtama Atama)> ValidateExamAssignmentAsync(
            int personelId, int dersId, int sinifId, int? donemId)
        {
            var personel = await personelRepo.GetPersonelByIdAsync(personelId)
                ?? throw new InvalidOperationException($"ID={personelId} olan öğretmen bulunamadı.");

            if (personel.DersId.HasValue && personel.DersId.Value != dersId)
                throw new InvalidOperationException("Yalnızca kendi branşınıza ait ders için sınav oluşturabilirsiniz.");

            var ders = await dersRepo.GetDersByIdAsync(dersId)
                ?? throw new InvalidOperationException($"ID={dersId} olan ders bulunamadı.");

            var sinif = await sinifRepo.GetSinifById(sinifId)
                ?? throw new InvalidOperationException($"ID={sinifId} olan sınıf bulunamadı.");

            var donem = donemId.HasValue
                ? await donemRepo.GetByIdAsync(donemId.Value)
                : await donemRepo.GetActiveAsync();

            if (donem == null)
                throw new InvalidOperationException(donemId.HasValue
                    ? $"ID={donemId.Value} olan dönem bulunamadı."
                    : "Aktif bir dönem bulunamadı.");

            var atama = await dersAtamaRepo.GetBySinifDersYilAsync(sinif.Sinif_Id, ders.Ders_Id, donem.AkademikYilId);
            if (atama == null || atama.PersonelId != personelId)
                throw new UnauthorizedAccessException("Bu sınıfta bu ders için atamanız (DersAtama) bulunmamaktadır.");

            return (donem, atama);
        }
    }
}
