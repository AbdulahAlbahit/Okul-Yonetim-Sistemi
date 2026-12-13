using Application.CreationDto;
using Application.DetailDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IDersService
    {
        Task<DersDetailDto> AddDersAsync(CreateAndUpdateDersDto ders);
        Task<DersDetailDto?> UpdateDersAsync(CreateAndUpdateDersDto ders, int id);
        Task<bool> DeleteDersAsync(int id);
        Task<DersDetailDto?> GetDersByIdAsync(int id);
        Task<List<DersDetailDto>> GetAllDersAsync();
        Task<PagedResultDto<DersDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<DersDetailDto?> GetDersByName(string name);
    }
}
