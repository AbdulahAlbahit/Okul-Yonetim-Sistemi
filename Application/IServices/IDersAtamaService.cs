using Application.CreationDto;
using Application.DetailDto;
using Application.UpdateDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IDersAtamaService
    {
        Task<List<DersAtamaDetailDto>> GetAllAsync(int? akademikYilId = null);
        Task<DersAtamaDetailDto?> GetByIdAsync(int id);
        Task<List<DersAtamaDetailDto>> GetBySinifIdAsync(int sinifId, int? akademikYilId = null);
        Task<List<DersAtamaDetailDto>> GetByPersonelIdAsync(int personelId, int? akademikYilId = null);
        Task<DersAtamaDetailDto> AddAsync(CreateDersAtamaDto dto);
        Task<DersAtamaDetailDto?> UpdateAsync(int id, UpdateDersAtamaDto dto);
        Task<bool> DeleteAsync(int id);
    }
}

