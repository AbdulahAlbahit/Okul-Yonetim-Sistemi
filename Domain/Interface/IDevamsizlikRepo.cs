using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IDevamsizlikRepo
    {
        Task<Devamsizlik> GetByIdAsync(int id);
        Task<List<Devamsizlik>> GetByIdsAsync(List<int> ids);
        Task<List<Devamsizlik>> GetByOgrenciIdAsync(int ogrenciId, int? donemId = null);
        Task<List<Devamsizlik>> GetBySinifAndTarihAsync(int sinifId, DateOnly tarih);
        Task<float> GetToplamOzursuzGunAsync(int ogrenciId, int donemId);
        Task<Dictionary<int, float>> GetToplamOzursuzGunlerAsync(List<int> ogrenciIds, int donemId);
        Task<Devamsizlik> AddAsync(Devamsizlik devamsizlik);
        Task AddRangeAsync(List<Devamsizlik> devamsizliklar);
        Task<Devamsizlik> UpdateAsync(Devamsizlik devamsizlik);
        Task<bool> DeleteAsync(int id);
    }
}
