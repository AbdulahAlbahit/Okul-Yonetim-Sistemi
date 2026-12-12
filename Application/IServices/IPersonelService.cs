using Application.CreationDto;
using Application.DetailDto;
using Application.UpdateDto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IPersonelService
    {
        Task<List<PersonelDetailDto>> GetAllPersonelsAsync();
        Task<PagedResultDto<PersonelDetailDto>> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<PersonelDetailDto> AddPersonelAsync(CreatedPersonelDto createdPersonel);
        Task<PersonelDetailDto?> GetPersonelByIdAsync(int id);
        Task<PersonelDetailDto?> UpdatePersonelAsync(UpdatePersonelDto personel, int PersonelId, int? actorUserId = null, string? actorGirisNo = null);
        Task<bool> DeletePersonelByIdAsync(int Id, int? actorUserId = null, string? actorGirisNo = null);
    }
}