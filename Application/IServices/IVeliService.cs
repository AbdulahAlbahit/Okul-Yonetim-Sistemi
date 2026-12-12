using Application.CreationDto;
using Application.DetailDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IVeliService
    {
        Task<List<VeliDetailDto>> GetAllVeliAsync();
        Task<PagedResultDto<VeliDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<VeliDetailDto?> GetVeliById(int id);
        Task<VeliDetailDto?> UpdateVeli(UpdateAndCreateVeli veli, int VeliId);
        Task<VeliDetailDto> AddVeli(UpdateAndCreateVeli veli);
        Task<bool> DeleteVeli(int id);
    }
}
