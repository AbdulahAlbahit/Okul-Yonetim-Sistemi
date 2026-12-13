using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IPersonelRepo
    {
        Task<List<Personel>> GetAllPersonelsAsync();
        Task<(List<Personel> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<Personel?> GetPersonelByIdAsync(int id);
        Task<Personel> AddPersonel(Personel personel);
        Task UpdatePersonel(Personel personel);
        Task<bool> DeletePersonelById(int Id);
        Task<List<Personel>> GetHocaByDersId(int dersId);
        Task<List<Personel>> GetHocalarByDersIdAsync(List<int> dersId);
        Task<bool> ExistsByTcAsync(string tc, int? excludeId = null);
    }
}
