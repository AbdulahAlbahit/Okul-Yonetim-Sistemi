using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IDersRepo
    {
        Task<Ders> AddDersAsync(Ders ders);
        Task UpdateDersAsync(Ders ders);
        Task<bool> DeleteDersAsync(int id);
        Task<Ders?> GetDersByIdAsync(int id);
        Task<List<Ders>> GetAllDersAsync();
        Task<(List<Ders> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<Ders?> GetDersByName(string name);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
        Task<List<Ders>> GetDerslerByIdsAsync(List<int> id);
    }
}
