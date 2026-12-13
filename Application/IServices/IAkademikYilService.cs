using Application.CreationDto;
using Application.DetailDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IAkademikYilService
    {
        Task<List<AkademikYilDetailDto>> GetAllAsync();
        Task<AkademikYilDetailDto> GetByIdAsync(int id);
        Task<AkademikYilDetailDto> GetActiveAsync();
        Task<AkademikYilDetailDto> AddAsync(CreateAkademikYilDto dto);

        Task<AkademikYilDetailDto> SetActiveAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}
