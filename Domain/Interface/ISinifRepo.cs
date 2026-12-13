using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface ISinifRepo
    {
        Task<IEnumerable<Sinif>> GetAllSinif();
        Task<(List<Sinif> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<Sinif?> GetSinifById(int id);
        Task<(Sinif? Sinif, int MevcutOgrenciSayisi)> GetSinifWithStudentCountAsync(int id);
        Task<Sinif?> GetSinifBySinifNo(string sinifNo);
        Task<bool> ExistsInYearAsync(string sinifNo, int? akademikYilId, int? excludeId = null);
        Task<Sinif> AddSinif(Sinif sinif);
        Task<Sinif> UpdateSinif(Sinif sinif);
        Task<bool> DeleteSinif(int id);
    }
}
