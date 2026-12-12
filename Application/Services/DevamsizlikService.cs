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
    public class DevamsizlikService(
        IDevamsizlikRepo repo,
        IOgrenciRepo ogrenciRepo,
        IDonemRepo donemRepo,
        IUserRepo userRepo,
        IBildirimService bildirimService,
        IMapper mapper) : IDevamsizlikService
    {
        private const float MaxOzursuzSinir = 10f;
        private const float MaxToplamSinir = 30f;

        public async Task<DevamsizlikDetailDto> GetByIdAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null) return null;
            return mapper.Map<DevamsizlikDetailDto>(entity);
        }

        public async Task<List<DevamsizlikDetailDto>> GetByOgrenciIdAsync(int ogrenciId, int? donemId = null)
        {
            var list = await repo.GetByOgrenciIdAsync(ogrenciId, donemId);
            return mapper.Map<List<DevamsizlikDetailDto>>(list);
        }

        public async Task<List<DevamsizlikDetailDto>> GetBySinifAndTarihAsync(int sinifId, DateOnly tarih)
        {
            var list = await repo.GetBySinifAndTarihAsync(sinifId, tarih);
            return mapper.Map<List<DevamsizlikDetailDto>>(list);
        }

        public async Task<OgrenciDevamsizlikOzetDto> GetOzetAsync(int ogrenciId, int? donemId = null)
        {
            var ogrenci = await ogrenciRepo.GetOgrenciByIdAsync(ogrenciId);
            if (ogrenci == null || ogrenci.Id == 0)
                return null;

            var donem = await ResolveDonemAsync(donemId);
            var kayitlar = await repo.GetByOgrenciIdAsync(ogrenciId, donem.Id);

            float ozursuz = kayitlar.Where(k => k.Tur == DevamsizlikTuru.Ozursuz).Sum(k => k.GunKarsiligi);
            float ozurlu = kayitlar.Where(k => k.Tur == DevamsizlikTuru.Ozurlu).Sum(k => k.GunKarsiligi);
            float faaliyet = kayitlar.Where(k => k.Tur == DevamsizlikTuru.Faaliyet).Sum(k => k.GunKarsiligi);
            float genelToplam = ozursuz + ozurlu;

            return new OgrenciDevamsizlikOzetDto
            {
                OgrenciId = ogrenci.Id,
                OgrenciAdSoyad = $"{ogrenci.Name} {ogrenci.SecondName}",
                OgrenciNo = ogrenci.Ogrenci_No,
                DonemId = donem.Id,
                DonemAd = donem.Ad,
                ToplamOzursuzGun = ozursuz,
                ToplamOzurluGun = ozurlu,
                ToplamFaaliyetGun = faaliyet,
                GenelToplam = genelToplam,
                KritikSinirAsildiMi = ozursuz > MaxOzursuzSinir || genelToplam > MaxToplamSinir,
                KalanOzursuzHakki = MathF.Max(0f, MaxOzursuzSinir - ozursuz),
                KalanToplamHakki = MathF.Max(0f, MaxToplamSinir - genelToplam)
            };
        }

        public async Task<DevamsizlikDetailDto> AddAsync(CreateDevamsizlikDto dto, int kaydedenUserId, int? kaydedenPersonelId)
        {
            var ogrenci = await ogrenciRepo.GetOgrenciByIdAsync(dto.OgrenciId);
            if (ogrenci == null || ogrenci.Id == 0)
                throw new InvalidOperationException($"ID={dto.OgrenciId} olan öğrenci bulunamadı.");

            var donem = await ResolveDonemAsync(dto.DonemId);
            float gunKarsiligi = HesaplaGunKarsiligi(dto.Sure, dto.GunKarsiligi);

            float oncekiOzursuz = dto.Tur == DevamsizlikTuru.Ozursuz
                ? await repo.GetToplamOzursuzGunAsync(dto.OgrenciId, donem.Id)
                : 0f;

            var entity = new Devamsizlik
            {
                OgrenciId = dto.OgrenciId,
                DonemId = donem.Id,
                DersId = dto.DersId,
                Tarih = dto.Tarih,
                Tur = dto.Tur,
                Sure = dto.Sure,
                GunKarsiligi = gunKarsiligi,
                Aciklama = dto.Aciklama,
                KaydedenUserId = kaydedenUserId,
                KaydedenPersonelId = kaydedenPersonelId
            };

            var added = await repo.AddAsync(entity);

            if (dto.Tur == DevamsizlikTuru.Ozursuz)
                await CheckAndNotifyThresholdsAsync(new List<(int OgrenciId, float Onceki, float Yeni)>
                {
                    (dto.OgrenciId, oncekiOzursuz, oncekiOzursuz + gunKarsiligi)
                });

            var full = await repo.GetByIdAsync(added.Id);
            return mapper.Map<DevamsizlikDetailDto>(full);
        }

        public async Task<List<DevamsizlikDetailDto>> AddTopluYoklamaAsync(BulkDevamsizlikDto dto, int kaydedenUserId, int? kaydedenPersonelId)
        {
            var donem = await ResolveDonemAsync(dto.DonemId);
            var sinifOgrencileri = await ogrenciRepo.GetOgrencilerBySinifIdAsync(dto.SinifId);
            var sinifOgrenciIds = sinifOgrencileri.Select(o => o.Id).ToHashSet();

            var ozursuzOgrenciIds = dto.Kayitlar
                .Where(k => k.Tur == DevamsizlikTuru.Ozursuz)
                .Select(k => k.OgrenciId)
                .Distinct()
                .ToList();

            var oncekiOzursuzler = ozursuzOgrenciIds.Count > 0
                ? await repo.GetToplamOzursuzGunlerAsync(ozursuzOgrenciIds, donem.Id)
                : new Dictionary<int, float>();

            var yeniKayitlar = new List<Devamsizlik>();

            foreach (var item in dto.Kayitlar)
            {
                if (!sinifOgrenciIds.Contains(item.OgrenciId))
                    throw new InvalidOperationException($"ID={item.OgrenciId} olan öğrenci ID={dto.SinifId} sınıfında bulunamadı.");

                float gunKarsiligi = HesaplaGunKarsiligi(item.Sure, item.GunKarsiligi);

                yeniKayitlar.Add(new Devamsizlik
                {
                    OgrenciId = item.OgrenciId,
                    DonemId = donem.Id,
                    DersId = dto.DersId,
                    Tarih = dto.Tarih,
                    Tur = item.Tur,
                    Sure = item.Sure,
                    GunKarsiligi = gunKarsiligi,
                    Aciklama = item.Aciklama,
                    KaydedenUserId = kaydedenUserId,
                    KaydedenPersonelId = kaydedenPersonelId
                });
            }

            await repo.AddRangeAsync(yeniKayitlar);

            var esikKontrolleri = yeniKayitlar
                .Where(k => k.Tur == DevamsizlikTuru.Ozursuz)
                .GroupBy(k => k.OgrenciId)
                .Select(g =>
                {
                    float onceki = oncekiOzursuzler.GetValueOrDefault(g.Key, 0f);
                    float eklenen = g.Sum(k => k.GunKarsiligi);
                    return (OgrenciId: g.Key, Onceki: onceki, Yeni: onceki + eklenen);
                })
                .ToList();

            await CheckAndNotifyThresholdsAsync(esikKontrolleri);

            var eklenenIds = yeniKayitlar.Select(k => k.Id).ToList();
            var kayitlarDetay = await repo.GetByIdsAsync(eklenenIds);
            return mapper.Map<List<DevamsizlikDetailDto>>(kayitlarDetay);
        }

        public async Task<DevamsizlikDetailDto> OzurluYapAsync(int id, OzurluYapDto dto)
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null) return null;

            entity.Tur = DevamsizlikTuru.Ozurlu;
            entity.Aciklama = dto.Aciklama;

            await repo.UpdateAsync(entity);
            var full = await repo.GetByIdAsync(id);
            return mapper.Map<DevamsizlikDetailDto>(full);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await repo.DeleteAsync(id);
        }

        private async Task<Donem> ResolveDonemAsync(int? donemId)
        {
            Donem donem = donemId.HasValue
                ? await donemRepo.GetByIdAsync(donemId.Value)
                : await donemRepo.GetActiveAsync();

            if (donem == null)
                throw new InvalidOperationException(donemId.HasValue
                    ? $"ID={donemId.Value} olan dönem bulunamadı."
                    : "Aktif bir dönem bulunamadı. Önce bir dönemi aktif yapın.");

            return donem;
        }

        private static float HesaplaGunKarsiligi(DevamsizlikSuresi sure, float? ozelDeger)
        {
            return sure switch
            {
                DevamsizlikSuresi.TamGun => 1.0f,
                DevamsizlikSuresi.YarimGun => 0.5f,
                DevamsizlikSuresi.DersSaati => ozelDeger is > 0 ? ozelDeger.Value : 0.2f,
                _ => 1.0f
            };
        }

        private async Task CheckAndNotifyThresholdsAsync(List<(int OgrenciId, float Onceki, float Yeni)> kontroller)
        {
            var uyarilacaklar = new List<(int OgrenciId, string Baslik, string Mesaj)>();

            foreach (var (ogrenciId, onceki, yeni) in kontroller)
            {
                if (onceki < 9f && yeni >= 9f)
                {
                    uyarilacaklar.Add((
                        ogrenciId,
                        "Kritik Devamsızlık Uyarısı",
                        $"Özürsüz devamsızlığınız {yeni} güne ulaştı. Yasal sınır {MaxOzursuzSinir} gündür!"));
                }
                else if (onceki < 7f && yeni >= 7f)
                {
                    uyarilacaklar.Add((
                        ogrenciId,
                        "Devamsızlık Uyarısı",
                        $"Özürsüz devamsızlığınız {yeni} güne ulaştı. Yasal sınır {MaxOzursuzSinir} gündür."));
                }
            }

            if (uyarilacaklar.Count == 0) return;

            var users = await userRepo.GetByOgrenciIdsAsync(uyarilacaklar.Select(u => u.OgrenciId).ToList());
            var userByOgrenciId = users
                .Where(u => u.Ogrenci_id.HasValue)
                .ToDictionary(u => u.Ogrenci_id!.Value, u => u.Id);

            var bildirimler = uyarilacaklar
                .Where(u => userByOgrenciId.ContainsKey(u.OgrenciId))
                .Select(u => (userByOgrenciId[u.OgrenciId], u.Baslik, u.Mesaj, BildirimTipi.DevamsizlikSinirUyarisi))
                .ToList();

            await bildirimService.CreateSystemNotificationsAsync(bildirimler);
        }
    }
}
