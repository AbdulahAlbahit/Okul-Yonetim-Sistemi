using Application.CreationDto;
using Application.DetailDto;
using Application.UpdateDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IMufredatService
    {
        Task<List<MufredatDetailDto>> GetAllAsync(int? akademikYilId = null, int? seviye = null, string? alan = null);
        Task<MufredatDetailDto?> GetByIdAsync(int id);
        Task<MufredatDetailDto> AddAsync(CreateMufredatDto dto);
        Task<MufredatDetailDto?> UpdateAsync(int id, UpdateMufredatDto dto);
        Task<bool> DeleteAsync(int id);
    }
}

