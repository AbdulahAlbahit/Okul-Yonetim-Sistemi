using Application.CreationDto;
using Application.DetailDto;
using Application.UpdateDto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IDevamsizlikService
    {
        Task<DevamsizlikDetailDto> GetByIdAsync(int id);
        Task<List<DevamsizlikDetailDto>> GetByOgrenciIdAsync(int ogrenciId, int? donemId = null);
        Task<List<DevamsizlikDetailDto>> GetBySinifAndTarihAsync(int sinifId, DateOnly tarih);
        Task<OgrenciDevamsizlikOzetDto> GetOzetAsync(int ogrenciId, int? donemId = null);
        Task<DevamsizlikDetailDto> AddAsync(CreateDevamsizlikDto dto, int kaydedenUserId, int? kaydedenPersonelId);
        Task<List<DevamsizlikDetailDto>> AddTopluYoklamaAsync(BulkDevamsizlikDto dto, int kaydedenUserId, int? kaydedenPersonelId);
        Task<DevamsizlikDetailDto> OzurluYapAsync(int id, OzurluYapDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
