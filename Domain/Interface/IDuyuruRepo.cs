using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IDuyuruRepo
    {
        Task<List<Duyuru>> GetAllAsync();
        Task<Duyuru> GetByIdAsync(int id);
        Task<List<Duyuru>> GetForUserAsync(Role role, int? sinifId);
        Task<Duyuru> AddAsync(Duyuru duyuru);
        Task<Duyuru> UpdateAsync(Duyuru duyuru, List<int> yeniSinifIds);
        Task<bool> DeleteAsync(int id);
    }
}
