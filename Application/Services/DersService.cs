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
    public class DersService(IDersRepo DersRepo, IMapper mapper) : IDersService
    {
        public async Task<DersDetailDto> AddDersAsync(CreateAndUpdateDersDto ders)
        {
            string normalizedName = ders.DersAdi.Trim();
            if (await DersRepo.ExistsByNameAsync(normalizedName))
                throw new InvalidOperationException($"'{normalizedName}' adında bir ders zaten mevcut.");

            var entity = mapper.Map<Ders>(ders);
            entity.DersAdi = normalizedName;

            var addedDers = await DersRepo.AddDersAsync(entity);
            return mapper.Map<DersDetailDto>(addedDers);
        }

        public async Task<bool> DeleteDersAsync(int id)
        {
            return await DersRepo.DeleteDersAsync(id);
        }

        public async Task<List<DersDetailDto>> GetAllDersAsync()
        {
            var dersler = await DersRepo.GetAllDersAsync();
            return dersler == null ? new List<DersDetailDto>() : mapper.Map<List<DersDetailDto>>(dersler);
        }

        public async Task<PagedResultDto<DersDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 20 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await DersRepo.GetPagedAsync(page, pageSize, search);
            return new PagedResultDto<DersDetailDto>
            {
                Items = mapper.Map<List<DersDetailDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<DersDetailDto?> GetDersByIdAsync(int id)
        {
            var ders = await DersRepo.GetDersByIdAsync(id);
            return ders == null ? null : mapper.Map<DersDetailDto>(ders);
        }

        public async Task<DersDetailDto?> GetDersByName(string name)
        {
            var ders = await DersRepo.GetDersByName(name);
            return ders == null ? null : mapper.Map<DersDetailDto>(ders);
        }

        public async Task<DersDetailDto?> UpdateDersAsync(CreateAndUpdateDersDto ders, int id)
        {
            var existingDers = await DersRepo.GetDersByIdAsync(id);
            if (existingDers == null) return null;

            string normalizedName = ders.DersAdi.Trim();
            if (await DersRepo.ExistsByNameAsync(normalizedName, id))
                throw new InvalidOperationException($"'{normalizedName}' adında bir ders zaten mevcut.");

            existingDers.DersAdi = normalizedName;
            await DersRepo.UpdateDersAsync(existingDers);

            var loaded = await DersRepo.GetDersByIdAsync(id);
            return mapper.Map<DersDetailDto>(loaded);
        }
    }
}
