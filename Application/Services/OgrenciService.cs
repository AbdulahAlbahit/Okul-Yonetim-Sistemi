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
    public class OgrenciService(
        IOgrenciRepo repo,
        ISinifRepo sinifRepo,
        IVeliRepo veliRepo,
        IUserRepo userRepo,
        IOgrenciKayitRepo kayitRepo,
        IAkademikYilRepo akademikYilRepo,
        IAuthService authService,
        IUnitOfWork unitOfWork,
        IAuditLogService auditLogService,
        IMapper mapper) : IOgrenciService
    {
        public async Task<List<OgrenciDetailDto>> GetAllOgrenciAsync()
        {
            var ogrenciler = await repo.GetAllOgrenciAsync();
            return mapper.Map<List<OgrenciDetailDto>>(ogrenciler);
        }

        public async Task<PagedResultDto<OgrenciDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 20 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await repo.GetPagedAsync(page, pageSize, search);
            return new PagedResultDto<OgrenciDetailDto>
            {
                Items = mapper.Map<List<OgrenciDetailDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<OgrenciDetailDto?> GetOgrenciByIdAsync(int id)
        {
            var ogrenci = await repo.GetOgrenciByIdAsync(id);
            return ogrenci == null ? null : mapper.Map<OgrenciDetailDto>(ogrenci);
        }

        public async Task<OgrenciDetailDto?> GetOgrenciByNoAsync(string ogrenciNo)
        {
            var ogrenci = await repo.GetOgrenciByNoAsync(ogrenciNo);
            return ogrenci == null ? null : mapper.Map<OgrenciDetailDto>(ogrenci);
        }

        public async Task<List<OgrenciDetailDto>> GetOgrencilerBySinifIdAsync(int sinifId)
        {
            var ogrenciler = await repo.GetOgrencilerBySinifIdAsync(sinifId);
            return mapper.Map<List<OgrenciDetailDto>>(ogrenciler);
        }

        public async Task<List<OgrenciDetailDto>> GetOgrencilerByVeliIdAsync(int veliId)
        {
            var ogrenciler = await repo.GetOgrencilerByVeliIdAsync(veliId);
            return mapper.Map<List<OgrenciDetailDto>>(ogrenciler);
        }

        public async Task<List<OgrenciKayitDetailDto>> GetKayitGecmisiAsync(int ogrenciId)
        {
            var list = await kayitRepo.GetByOgrenciIdAsync(ogrenciId);
            return mapper.Map<List<OgrenciKayitDetailDto>>(list);
        }

        public async Task<OgrenciDetailDto> AddOgrenciAsync(CreateOgrenciDto createDto)
        {
            if (await repo.ExistsByNoAsync(createDto.Ogrenci_No))
                throw new InvalidOperationException($"'{createDto.Ogrenci_No}' numaralı öğrenci sistemde zaten kayıtlı.");

            var (sinif, mevcutSayi) = await sinifRepo.GetSinifWithStudentCountAsync(createDto.Sinif_Id);
            if (sinif == null)
                throw new InvalidOperationException($"ID={createDto.Sinif_Id} olan sınıf bulunamadı.");

            var veli = await veliRepo.GetVeliById(createDto.Veli_Id);
            if (veli == null)
                throw new InvalidOperationException($"ID={createDto.Veli_Id} olan veli bulunamadı.");

            if (mevcutSayi >= sinif.Kapasite)
                throw new InvalidOperationException($"'{sinif.SinifNo}' sınıfının kapasitesi ({sinif.Kapasite}) dolmuştur.");

            int? akademikYilId = sinif.AkademikYilId ?? (await akademikYilRepo.GetActiveAsync())?.Id;
            var ogrenci = mapper.Map<Ogrenci>(createDto);

            int newId = await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var result = await repo.AddWithoutSaveAsync(ogrenci);
                await authService.CreateUserForOgrenciAsync(result);

                if (akademikYilId.HasValue)
                {
                    await kayitRepo.AddWithoutSaveAsync(new OgrenciKayit
                    {
                        Ogrenci = result,
                        SinifId = sinif.Sinif_Id,
                        AkademikYilId = akademikYilId.Value,
                        KayitTarihi = DateTime.UtcNow,
                        AktifMi = true
                    });
                }

                await unitOfWork.SaveChangesAsync();

                return result.Id;
            });

            var savedOgrenci = await repo.GetOgrenciByIdAsync(newId);
            return mapper.Map<OgrenciDetailDto>(savedOgrenci);
        }

        public async Task<OgrenciDetailDto?> UpdateOgrenciAsync(int id, UpdateOgrenciDto updateDto)
        {
            var existing = await repo.GetOgrenciByIdAsync(id);
            if (existing == null) return null;

            var (sinif, mevcutSayi) = await sinifRepo.GetSinifWithStudentCountAsync(updateDto.Sinif_Id);
            if (sinif == null)
                throw new InvalidOperationException($"ID={updateDto.Sinif_Id} olan sınıf bulunamadı.");

            var veli = await veliRepo.GetVeliById(updateDto.Veli_Id);
            if (veli == null)
                throw new InvalidOperationException($"ID={updateDto.Veli_Id} olan veli bulunamadı.");

            if (existing.Sinif_Id != updateDto.Sinif_Id)
            {
                if (mevcutSayi >= sinif.Kapasite)
                    throw new InvalidOperationException($"'{sinif.SinifNo}' sınıfının kapasitesi ({sinif.Kapasite}) dolmuştur.");
            }

            bool sinifChanged = existing.Sinif_Id != updateDto.Sinif_Id;
            mapper.Map(updateDto, existing);
            existing.sinif = null!;
            existing.veli = null!;

            await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await repo.UpdateWithoutSaveAsync(existing);

                if (sinifChanged)
                    await UpsertKayitAsync(id, sinif.Sinif_Id, sinif.AkademikYilId);

                await unitOfWork.SaveChangesAsync();
            });

            var savedOgrenci = await repo.GetOgrenciByIdAsync(id);
            return mapper.Map<OgrenciDetailDto>(savedOgrenci);
        }

        public async Task<OgrenciDetailDto?> NakilEtAsync(
            int ogrenciId,
            NakilOgrenciDto dto,
            int? actorUserId = null,
            string? actorGirisNo = null)
        {
            var ogrenci = await repo.GetOgrenciByIdAsync(ogrenciId);
            if (ogrenci == null) return null;

            var eskiSinif = await sinifRepo.GetSinifById(ogrenci.Sinif_Id);
            var yeniSinif = await sinifRepo.GetSinifById(dto.YeniSinifId);
            if (yeniSinif == null)
                throw new InvalidOperationException($"ID={dto.YeniSinifId} olan hedef sınıf bulunamadı.");

            if (ogrenci.Sinif_Id == dto.YeniSinifId)
                throw new InvalidOperationException("Öğrenci zaten seçilen sınıfa kayıtlıdır.");

            int mevcutSayi = await repo.CountBySinifIdAsync(dto.YeniSinifId, ogrenciId);
            if (mevcutSayi >= yeniSinif.Kapasite)
                throw new InvalidOperationException($"'{yeniSinif.SinifNo}' sınıfının kapasitesi ({yeniSinif.Kapasite}) dolmuştur.");

            if (eskiSinif != null && eskiSinif.AkademikYilId == yeniSinif.AkademikYilId && eskiSinif.Seviye != yeniSinif.Seviye)
                throw new InvalidOperationException("Aynı akademik yıl içinde farklı sınıf seviyesine nakil yapılamaz.");

            int? akademikYilId = dto.AkademikYilId ?? yeniSinif.AkademikYilId ?? (await akademikYilRepo.GetActiveAsync())?.Id;

            ogrenci.Sinif_Id = dto.YeniSinifId;
            ogrenci.sinif = null!;
            ogrenci.veli = null!;

            await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await repo.UpdateOgrenciAsync(ogrenci);
                await UpsertKayitAsync(ogrenciId, yeniSinif.Sinif_Id, akademikYilId);
                await auditLogService.LogAsync(
                    actorUserId,
                    actorGirisNo,
                    "SinifNakil",
                    "Ogrenci",
                    ogrenciId.ToString(),
                    $"{eskiSinif?.SinifNo ?? "?"} -> {yeniSinif.SinifNo}");
            });

            var saved = await repo.GetOgrenciByIdAsync(ogrenciId);
            return mapper.Map<OgrenciDetailDto>(saved);
        }

        public async Task<bool> DeleteOgrenciAsync(int id, int? actorUserId = null, string? actorGirisNo = null)
        {
            var existing = await repo.GetOgrenciByIdAsync(id);
            if (existing == null) return false;

            return await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await userRepo.DeleteByOgrenciIdAsync(id);
                var deleted = await repo.DeleteOgrenciAsync(id);
                if (deleted)
                    await auditLogService.LogAsync(actorUserId, actorGirisNo, "Silme", "Ogrenci", id.ToString(), existing.Ogrenci_No);
                return deleted;
            });
        }

        private async Task UpsertKayitAsync(int ogrenciId, int sinifId, int? akademikYilId)
        {
            int? resolvedYilId = akademikYilId ?? (await akademikYilRepo.GetActiveAsync())?.Id;
            if (!resolvedYilId.HasValue) return;

            var existingKayit = await kayitRepo.GetByOgrenciAndYilAsync(ogrenciId, resolvedYilId.Value);
            if (existingKayit != null)
            {
                await kayitRepo.DeactivateAllForOgrenciAsync(ogrenciId);
                existingKayit.SinifId = sinifId;
                existingKayit.AktifMi = true;
                existingKayit.KayitTarihi = DateTime.UtcNow;
                await kayitRepo.UpdateAsync(existingKayit);
            }
            else
            {
                await kayitRepo.DeactivateAllForOgrenciAsync(ogrenciId);
                await kayitRepo.AddAsync(new OgrenciKayit
                {
                    OgrenciId = ogrenciId,
                    SinifId = sinifId,
                    AkademikYilId = resolvedYilId.Value,
                    KayitTarihi = DateTime.UtcNow,
                    AktifMi = true
                });
            }
        }
    }
}
