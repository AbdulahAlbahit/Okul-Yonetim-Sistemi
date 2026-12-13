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
    public class PersonelService(
        IPersonelRepo repo,
        IDersRepo dersRepo,
        IUserRepo userRepo,
        IAuthService authService,
        IUnitOfWork unitOfWork,
        IAuditLogService auditLogService,
        IMapper mapper) : IPersonelService
    {
        public async Task<PersonelDetailDto> AddPersonelAsync(CreatedPersonelDto createdPersonel)
        {
            if (await repo.ExistsByTcAsync(createdPersonel.TC))
                throw new InvalidOperationException($"'{createdPersonel.TC}' TC kimlik numarasına sahip personel zaten mevcut.");

            ValidateMudurAtamasi(createdPersonel.jobTitle);
            await ValidatePersonelDersAsync(createdPersonel.jobTitle, createdPersonel.DersId);

            var personel = mapper.Map<Personel>(createdPersonel);

            var savedId = await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var yeniPer = await repo.AddPersonel(personel);
                await authService.CreateUserForPersonelAsync(yeniPer);
                return yeniPer.PerId;
            });

            var loaded = await repo.GetPersonelByIdAsync(savedId);
            return mapper.Map<PersonelDetailDto>(loaded);
        }

        public async Task<bool> DeletePersonelByIdAsync(int Id, int? actorUserId = null, string? actorGirisNo = null)
        {
            var existing = await repo.GetPersonelByIdAsync(Id);
            if (existing == null) return false;

            return await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await userRepo.DeleteByPersonelIdAsync(Id);
                var deleted = await repo.DeletePersonelById(Id);
                if (deleted)
                    await auditLogService.LogAsync(actorUserId, actorGirisNo, "Silme", "Personel", Id.ToString(), existing.Name);
                return deleted;
            });
        }

        public async Task<List<PersonelDetailDto>> GetAllPersonelsAsync()
        {
            var list = await repo.GetAllPersonelsAsync();
            return mapper.Map<List<PersonelDetailDto>>(list);
        }

        public async Task<PagedResultDto<PersonelDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 20 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await repo.GetPagedAsync(page, pageSize, search);
            return new PagedResultDto<PersonelDetailDto>
            {
                Items = mapper.Map<List<PersonelDetailDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PersonelDetailDto?> GetPersonelByIdAsync(int id)
        {
            var personel = await repo.GetPersonelByIdAsync(id);
            return personel == null ? null : mapper.Map<PersonelDetailDto>(personel);
        }

        public async Task<PersonelDetailDto?> UpdatePersonelAsync(
            UpdatePersonelDto personel,
            int PersonelId,
            int? actorUserId = null,
            string? actorGirisNo = null)
        {
            var existingPersonel = await repo.GetPersonelByIdAsync(PersonelId);
            if (existingPersonel == null) return null;

            ValidateMudurAtamasi(personel.jobTitle, existingPersonel.jobTitle);
            await ValidatePersonelDersAsync(personel.jobTitle, personel.DersId);

            var eskiJobTitle = existingPersonel.jobTitle;
            mapper.Map(personel, existingPersonel);

            await unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await repo.UpdatePersonel(existingPersonel);

                var user = await userRepo.GetByPersonelIdAsync(PersonelId);
                if (user != null)
                {
                    var newRole = AuthService.MapJobTitleToRole(existingPersonel.jobTitle);
                    if (user.Role != newRole)
                    {
                        user.Role = newRole;
                        user.TokenVersion++;
                        await userRepo.UpdateAsync(user);
                    }
                }

                if (eskiJobTitle != existingPersonel.jobTitle)
                {
                    await auditLogService.LogAsync(
                        actorUserId,
                        actorGirisNo,
                        "UnvanVeRolDegisikligi",
                        "Personel",
                        PersonelId.ToString(),
                        $"{eskiJobTitle} -> {existingPersonel.jobTitle}");
                }
            });

            var loaded = await repo.GetPersonelByIdAsync(PersonelId);
            return mapper.Map<PersonelDetailDto>(loaded);
        }

        private async Task ValidatePersonelDersAsync(JobTitle jobTitle, int? dersId)
        {
            if (jobTitle == JobTitle.Ogretmen && !dersId.HasValue)
                throw new InvalidOperationException("Öğretmen unvanı için ders atanması zorunludur.");

            if (dersId.HasValue)
            {
                var ders = await dersRepo.GetDersByIdAsync(dersId.Value);
                if (ders == null)
                    throw new InvalidOperationException($"ID={dersId.Value} olan ders bulunamadı.");
            }
        }

        private static void ValidateMudurAtamasi(JobTitle requestedJobTitle, JobTitle? existingJobTitle = null)
        {
            if (requestedJobTitle == JobTitle.Mudur && existingJobTitle != JobTitle.Mudur)
                throw new InvalidOperationException("Müdür unvanı terfi yoluyla verilemez; müdür ataması bakanlık tarafından yapılmalıdır.");
        }
    }
}
