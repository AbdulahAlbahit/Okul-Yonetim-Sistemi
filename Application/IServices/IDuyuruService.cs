using Application.CreationDto;
using Application.DetailDto;
using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IDuyuruService
    {
        Task<List<DuyuruDetailDto>> GetAllAsync();
        Task<DuyuruDetailDto> GetByIdAsync(int id);
        Task<List<DuyuruDetailDto>> GetForCurrentUserAsync(int currentUserId, Role currentRole);
        Task<DuyuruDetailDto> AddAsync(CreateDuyuruDto dto, int yayinlayanUserId, int? yayinlayanPersonelId);
        Task<DuyuruDetailDto> UpdateAsync(int id, CreateDuyuruDto dto, int currentUserId, bool isMudur);
        Task<bool> DeleteAsync(int id, int currentUserId, bool isMudur);
    }
}
