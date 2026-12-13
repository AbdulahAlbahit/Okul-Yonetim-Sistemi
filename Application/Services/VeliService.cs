using Application.CreationDto;
using Application.DetailDto;
using Application.IServices;
using AutoMapper;
using Domain.Entity;
using Domain.Interface;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class VeliService(IMapper mapper, IVeliRepo repo) : IVeliService
    {
        public async Task<VeliDetailDto> AddVeli(UpdateAndCreateVeli veli)
        {
            var entity = mapper.Map<Veli>(veli);
            var addedVeli = await repo.AddVeli(entity);
            return mapper.Map<VeliDetailDto>(addedVeli);
        }

        public async Task<bool> DeleteVeli(int id)
        {
            return await repo.DeleteVeli(id);
        }

        public async Task<List<VeliDetailDto>> GetAllVeliAsync()
        {
            var list = await repo.GetAllVeliAsync();
            return list == null ? new List<VeliDetailDto>() : mapper.Map<List<VeliDetailDto>>(list);
        }

        public async Task<PagedResultDto<VeliDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 20 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await repo.GetPagedAsync(page, pageSize, search);
            return new PagedResultDto<VeliDetailDto>
            {
                Items = mapper.Map<List<VeliDetailDto>>(items),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<VeliDetailDto?> GetVeliById(int id)
        {
            var veli = await repo.GetVeliById(id);
            return veli == null ? null : mapper.Map<VeliDetailDto>(veli);
        }

        public async Task<VeliDetailDto?> UpdateVeli(UpdateAndCreateVeli veli, int VeliId)
        {
            var existingVeli = await repo.GetVeliById(VeliId);
            if (existingVeli == null) return null;

            mapper.Map(veli, existingVeli);
            await repo.UpdateVeli(existingVeli);
            return mapper.Map<VeliDetailDto>(existingVeli);
        }
    }
}
