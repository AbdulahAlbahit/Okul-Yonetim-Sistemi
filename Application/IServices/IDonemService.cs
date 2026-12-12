using Application.CreationDto;
using Application.DetailDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IDonemService
    {
        Task<List<DonemDetailDto>> GetAllAsync();
        Task<List<DonemDetailDto>> GetByAkademikYilIdAsync(int akademikYilId);
        Task<DonemDetailDto> GetByIdAsync(int id);
        Task<DonemDetailDto> GetActiveAsync();
        Task<DonemDetailDto> AddAsync(CreateDonemDto dto);

        Task<DonemDetailDto> SetActiveAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}
