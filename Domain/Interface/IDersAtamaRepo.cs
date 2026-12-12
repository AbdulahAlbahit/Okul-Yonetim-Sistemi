using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IDersAtamaRepo
    {
        Task<List<DersAtama>> GetAllAsync(int? akademikYilId = null);
        Task<DersAtama?> GetByIdAsync(int id);
        Task<List<DersAtama>> GetBySinifIdAsync(int sinifId, int? akademikYilId = null);
        Task<List<DersAtama>> GetByPersonelIdAsync(int personelId, int? akademikYilId = null);
        Task<DersAtama?> GetBySinifDersYilAsync(int sinifId, int dersId, int akademikYilId);
        Task<DersAtama> AddAsync(DersAtama atama);
        Task<DersAtama> UpdateAsync(DersAtama atama);
        Task<bool> DeleteAsync(int id);
    }
}

