using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using Application.UpdateDto;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class OgrenciSinavService(
        IOgrenciSinavRepo repo,
        ISinavRepo sinavRepo,
        IOgrenciRepo ogrenciRepo,
        IDonemRepo donemRepo,
        IMufredatRepo mufredatRepo,
        IAuditLogService auditLogService,
        IMapper mapper) : IOgrenciSinavService
    {
        public async Task<List<OgrenciSinavDetailDto>> GetAllOgrenciSinavAsync()
        {
            var sinavlar = await repo.GetAllOgrenciSinavAsync();
            return mapper.Map<List<OgrenciSinavDetailDto>>(sinavlar);
        }

        public async Task<OgrenciSinavDetailDto?> GetOgrenciSinavByIdAsync(int id)
        {
            var result = await repo.GetOgrenciSinavByIdAsync(id);
            return result == null ? null : mapper.Map<OgrenciSinavDetailDto>(result);
        }

        public async Task<List<OgrenciSinavDetailDto>> GetOgrenciSinavlarBySinavIdAsync(int sinavId)
        {
            var sinavlar = await repo.GetOgrenciSinavlarBySinavIdAsync(sinavId);
            return mapper.Map<List<OgrenciSinavDetailDto>>(sinavlar);
        }

        public async Task<List<OgrenciSinavDetailDto>> GetOgrenciSinavlarByOgrenciIdAsync(int ogrenciId)
        {
            var sinavlar = await repo.GetOgrenciSinavlarByOgrenciIdAsync(ogrenciId);
            return mapper.Map<List<OgrenciSinavDetailDto>>(sinavlar);
        }

        public async Task<OgrenciDersSonucDto?> CalculatePassStatusAsync(int ogrenciId, int dersId, int? donemId = null)
        {
            int? resolvedDonemId = donemId ?? (await donemRepo.GetActiveAsync())?.Id;
            var sinavlar = await repo.GetOgrenciSinavlarByOgrenciAndDersIdAsync(ogrenciId, dersId, resolvedDonemId);

            if (sinavlar == null || sinavlar.Count == 0)
                return null;

            var firstRecord = sinavlar.First();
            string ogrenciAd = firstRecord.Ogrenci != null ? $"{firstRecord.Ogrenci.Name} {firstRecord.Ogrenci.SecondName}" : "";
            string dersAd = firstRecord.Sinav?.ders != null ? firstRecord.Sinav.ders.DersAdi : "";

            float? GetScore(SinavType type) =>
                sinavlar.FirstOrDefault(s => s.Sinav.SinavType == type)?.Not;

            var y1 = GetScore(SinavType.Yazili1);
            var y2 = GetScore(SinavType.Yazili2);
            var p1 = GetScore(SinavType.Performans1);
            var p2 = GetScore(SinavType.Performans2);
            var proje = GetScore(SinavType.Proje);

            float ortalama = (float)Math.Round(sinavlar.Average(s => s.Not), 2);
            string durum = (y1.HasValue && y2.HasValue)
                ? (ortalama >= 50f ? "Geçti" : "Kaldı")
                : "Not Girişi Devam Ediyor";

            return new OgrenciDersSonucDto
            {
                OgrenciAdSoyad = ogrenciAd,
                DersAdi = dersAd,
                Yazili1Notu = y1,
                Yazili2Notu = y2,
                Performans1Notu = p1,
                Performans2Notu = p2,
                ProjeNotu = proje,
                Ortalama = ortalama,
                Durum = durum
            };
        }

        public async Task<OgrenciGenelOrtalamaDto?> CalculateGenelOrtalamaAsync(int ogrenciId, int? donemId = null)
        {
            var ogrenci = await ogrenciRepo.GetOgrenciByIdAsync(ogrenciId);
            if (ogrenci == null) return null;

            var donem = donemId.HasValue
                ? await donemRepo.GetByIdAsync(donemId.Value)
                : await donemRepo.GetActiveAsync();

            if (donem == null)
                throw new InvalidOperationException("Dönem bulunamadı.");

            var notlar = await repo.GetOgrenciSinavlarByOgrenciAndDonemAsync(ogrenciId, donem.Id);
            var mufredatList = ogrenci.sinif != null
                ? await mufredatRepo.GetAllAsync(donem.AkademikYilId, ogrenci.sinif.Seviye, ogrenci.sinif.Alan)
                : new List<Mufredat>();

            var saatByDersId = mufredatList.ToDictionary(m => m.DersId, m => m.HaftalikSaat);

            var dersOrtalamalari = notlar
                .GroupBy(n => new { n.Sinav.Ders_Id, DersAdi = n.Sinav.ders?.DersAdi ?? string.Empty })
                .Select(g => new DersOrtalamaItemDto
                {
                    DersId = g.Key.Ders_Id,
                    DersAdi = g.Key.DersAdi,
                    HaftalikSaat = saatByDersId.TryGetValue(g.Key.Ders_Id, out int saat) ? saat : 1,
                    Ortalama = (float)Math.Round(g.Average(x => x.Not), 2)
                })
                .ToList();

            float normalOrtalama = dersOrtalamalari.Count > 0
                ? (float)Math.Round(dersOrtalamalari.Average(d => d.Ortalama), 2)
                : 0f;

            int toplamSaat = dersOrtalamalari.Sum(d => d.HaftalikSaat);
            float agirlikliOrtalama = toplamSaat > 0
                ? (float)Math.Round(dersOrtalamalari.Sum(d => d.Ortalama * d.HaftalikSaat) / toplamSaat, 2)
                : 0f;

            return new OgrenciGenelOrtalamaDto
            {
                OgrenciId = ogrenci.Id,
                OgrenciAdSoyad = $"{ogrenci.Name} {ogrenci.SecondName}",
                DonemId = donem.Id,
                DonemAd = donem.Ad,
                DersOrtalamalari = dersOrtalamalari,
                NormalOrtalama = normalOrtalama,
                AgirlikliOrtalama = agirlikliOrtalama
            };
        }

        public async Task<OgrenciSinavDetailDto> AddOgrenciSinavAsync(
            CreateOgrenciSinavDto createDto,
            int loggedInPersonelId,
            int? actorUserId = null,
            string? actorGirisNo = null)
        {
            var sinav = await sinavRepo.GetSinavByIdAsync(createDto.Sinav_id)
                ?? throw new InvalidOperationException($"ID={createDto.Sinav_id} olan sınav bulunamadı.");

            if (sinav.Hoca_Id != loggedInPersonelId)
                throw new UnauthorizedAccessException("Yalnızca kendi sınavlarınıza not girişi yapabilirsiniz.");

            var ogrenci = await ogrenciRepo.GetOgrenciByIdAsync(createDto.Ogrenci_id)
                ?? throw new InvalidOperationException($"ID={createDto.Ogrenci_id} olan öğrenci bulunamadı.");

            if (sinav.Sinif_Id.HasValue && ogrenci.Sinif_Id != sinav.Sinif_Id.Value)
                throw new InvalidOperationException("Bu öğrenci sınavın tanımlandığı sınıfa kayıtlı değildir.");

            if (await repo.ExistsAsync(createDto.Ogrenci_id, createDto.Sinav_id))
                throw new InvalidOperationException("Bu öğrenci için bu sınava ait not zaten girilmiştir.");

            var sinavNot = mapper.Map<OgrenciSinav>(createDto);
            var result = await repo.AddOgrenciSinavAsync(sinavNot);

            await auditLogService.LogAsync(
                actorUserId,
                actorGirisNo,
                "NotEkleme",
                "OgrenciSinav",
                result.Ogrenci_Sinav_Id.ToString(),
                $"OgrenciId={createDto.Ogrenci_id}, SinavId={createDto.Sinav_id}, Not={createDto.Not}");

            var saved = await repo.GetOgrenciSinavByIdAsync(result.Ogrenci_Sinav_Id);
            return mapper.Map<OgrenciSinavDetailDto>(saved);
        }

        public async Task<OgrenciSinavDetailDto?> UpdateOgrenciSinavAsync(
            int id,
            UpdateOgrenciSinavDto updateDto,
            int loggedInPersonelId,
            int? actorUserId = null,
            string? actorGirisNo = null)
        {
            var existing = await repo.GetOgrenciSinavByIdAsync(id);
            if (existing == null) return null;

            if (existing.Sinav == null || existing.Sinav.Hoca_Id != loggedInPersonelId)
                throw new UnauthorizedAccessException("Yalnızca kendi sınavlarınızdaki notları güncelleyebilirsiniz.");

            float eskiNot = existing.Not;
            existing.Not = updateDto.Not;
            existing.Ogrenci = null!;
            existing.Sinav = null!;

            await repo.UpdateOgrenciSinavAsync(existing);

            await auditLogService.LogAsync(
                actorUserId,
                actorGirisNo,
                "NotGuncelleme",
                "OgrenciSinav",
                id.ToString(),
                $"Not: {eskiNot} -> {updateDto.Not}");

            var saved = await repo.GetOgrenciSinavByIdAsync(id);
            return mapper.Map<OgrenciSinavDetailDto>(saved);
        }

        public async Task<bool> DeleteOgrenciSinavAsync(
            int id,
            int loggedInPersonelId,
            int? actorUserId = null,
            string? actorGirisNo = null)
        {
            var existing = await repo.GetOgrenciSinavByIdAsync(id);
            if (existing == null) return false;

            if (existing.Sinav == null || existing.Sinav.Hoca_Id != loggedInPersonelId)
                throw new UnauthorizedAccessException("Yalnızca kendi sınavlarınızdaki notları silebilirsiniz.");

            var deleted = await repo.DeleteOgrenciSinavAsync(id);
            if (deleted)
            {
                await auditLogService.LogAsync(
                    actorUserId,
                    actorGirisNo,
                    "NotSilme",
                    "OgrenciSinav",
                    id.ToString(),
                    $"OgrenciId={existing.Ogrenci_id}, SinavId={existing.Sinav_id}");
            }
            return deleted;
        }
    }
}
