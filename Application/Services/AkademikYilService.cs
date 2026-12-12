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
    public class AkademikYilService(IAkademikYilRepo repo, IMapper mapper) : IAkademikYilService
    {
        public async Task<List<AkademikYilDetailDto>> GetAllAsync()
        {
            var list = await repo.GetAllAsync();
            return mapper.Map<List<AkademikYilDetailDto>>(list);
        }

        public async Task<AkademikYilDetailDto> GetByIdAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null) return null;
            return mapper.Map<AkademikYilDetailDto>(entity);
        }

        public async Task<AkademikYilDetailDto> GetActiveAsync()
        {
            var entity = await repo.GetActiveAsync();
            if (entity == null) return null;
            return mapper.Map<AkademikYilDetailDto>(entity);
        }

        public async Task<AkademikYilDetailDto> AddAsync(CreateAkademikYilDto dto)
        {
            if (await repo.ExistsByAdAsync(dto.Ad))
                throw new InvalidOperationException($"'{dto.Ad}' adında bir akademik yıl zaten mevcut.");

            if (dto.BitisTarihi <= dto.BaslangicTarihi)
                throw new InvalidOperationException("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

            var entity = mapper.Map<AkademikYil>(dto);
            var result = await repo.AddAsync(entity);
            return mapper.Map<AkademikYilDetailDto>(result);
        }

        public async Task<AkademikYilDetailDto> SetActiveAsync(int id)
        {
            var result = await repo.SetActiveAsync(id);
            if (result == null)
                throw new InvalidOperationException($"ID={id} olan akademik yıl bulunamadı.");
            return mapper.Map<AkademikYilDetailDto>(result);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await repo.GetByIdAsync(id);
            if (entity == null) return false;
            if (entity.IsActive)
                throw new InvalidOperationException("Aktif akademik yıl silinemez. Önce başka bir yılı aktif yapın.");
            return await repo.DeleteAsync(id);
        }
    }
}
