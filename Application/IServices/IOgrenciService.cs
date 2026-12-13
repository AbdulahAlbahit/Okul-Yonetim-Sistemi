using Application.CreationDto;
using Application.DetailDto;
using Application.UpdateDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IOgrenciService
    {
        Task<List<OgrenciDetailDto>> GetAllOgrenciAsync();
        Task<PagedResultDto<OgrenciDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<OgrenciDetailDto?> GetOgrenciByIdAsync(int id);
        Task<OgrenciDetailDto?> GetOgrenciByNoAsync(string ogrenciNo);
        Task<List<OgrenciDetailDto>> GetOgrencilerBySinifIdAsync(int sinifId);
        Task<List<OgrenciDetailDto>> GetOgrencilerByVeliIdAsync(int veliId);
        Task<List<OgrenciKayitDetailDto>> GetKayitGecmisiAsync(int ogrenciId);
        Task<OgrenciDetailDto> AddOgrenciAsync(CreateOgrenciDto createDto);
        Task<OgrenciDetailDto?> UpdateOgrenciAsync(int id, UpdateOgrenciDto updateDto);
        Task<OgrenciDetailDto?> NakilEtAsync(int ogrenciId, NakilOgrenciDto dto, int? actorUserId = null, string? actorGirisNo = null);
        Task<bool> DeleteOgrenciAsync(int id, int? actorUserId = null, string? actorGirisNo = null);
    }
}
