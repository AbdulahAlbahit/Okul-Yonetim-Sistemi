using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IOgrenciKayitRepo
    {
        Task<List<OgrenciKayit>> GetByOgrenciIdAsync(int ogrenciId);
        Task<OgrenciKayit?> GetByOgrenciAndYilAsync(int ogrenciId, int akademikYilId);
        Task<OgrenciKayit> AddAsync(OgrenciKayit kayit);
        Task<OgrenciKayit> AddWithoutSaveAsync(OgrenciKayit kayit);
        Task UpdateAsync(OgrenciKayit kayit);
        Task UpdateWithoutSaveAsync(OgrenciKayit kayit);
        Task DeactivateAllForOgrenciAsync(int ogrenciId);
    }
}

