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
    public class DonemService(IDonemRepo repo, IAkademikYilRepo akademikYilRepo, IMapper mapper) : IDonemService
    {
        public async Task<List<DonemDetailDto>> GetAllAsync()
        {
            var list = await repo.GetAllAsync();
            return mapper.Map<List<DonemDetailDto>>(list);
        }

        public async Task<List<DonemDetailDto>> GetByAkademikYilIdAsync(int akademikYilId)
        {
            var list = await repo.GetByAkademikYilIdAsync(akademikYilId);
            return mapper.Map<List<DonemDetailDto>>(list);
        }

        public async Task<DonemDetailDto> GetByIdAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null) return null;
            return mapper.Map<DonemDetailDto>(entity);
        }

        public async Task<DonemDetailDto> GetActiveAsync()
        {
            var entity = await repo.GetActiveAsync();
            if (entity == null) return null;
            return mapper.Map<DonemDetailDto>(entity);
        }

        public async Task<DonemDetailDto> AddAsync(CreateDonemDto dto)
        {
            var akademikYil = await akademikYilRepo.GetByIdAsync(dto.AkademikYilId);
            if (akademikYil == null)
                throw new InvalidOperationException($"ID={dto.AkademikYilId} olan akademik yıl bulunamadı.");

            if (dto.BitisTarihi <= dto.BaslangicTarihi)
                throw new InvalidOperationException("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

            var entity = mapper.Map<Donem>(dto);
            var result = await repo.AddAsync(entity);
            var fullEntity = await repo.GetByIdAsync(result.Id);
            return mapper.Map<DonemDetailDto>(fullEntity);
        }

        public async Task<DonemDetailDto> SetActiveAsync(int id)
        {
            var result = await repo.SetActiveAsync(id);
            if (result == null)
                throw new InvalidOperationException($"ID={id} olan dönem bulunamadı.");
            var fullEntity = await repo.GetByIdAsync(result.Id);
            return mapper.Map<DonemDetailDto>(fullEntity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null) return false;
            if (entity.IsActive)
                throw new InvalidOperationException("Aktif dönem silinemez. Önce başka bir dönemi aktif yapın.");
            return await repo.DeleteAsync(id);
        }
    }
}
