using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IOgrenciRepo
    {
        Task<List<Ogrenci>> GetAllOgrenciAsync();
        Task<(List<Ogrenci> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<Ogrenci?> GetOgrenciByIdAsync(int id);
        Task<Ogrenci?> GetOgrenciByNoAsync(string ogrenciNo);
        Task<List<Ogrenci>> GetOgrencilerBySinifIdAsync(int sinifId);
        Task<List<Ogrenci>> GetOgrencilerByVeliIdAsync(int veliId);
        Task<int> CountBySinifIdAsync(int sinifId, int? excludeOgrenciId = null);
        Task<bool> ExistsByNoAsync(string ogrenciNo, int? excludeId = null);
        Task<Ogrenci> AddOgrenciAsync(Ogrenci ogrenci);
        Task<Ogrenci> AddWithoutSaveAsync(Ogrenci ogrenci);
        Task<Ogrenci> UpdateOgrenciAsync(Ogrenci ogrenci);
        Task<Ogrenci> UpdateWithoutSaveAsync(Ogrenci ogrenci);
        Task<bool> DeleteOgrenciAsync(int id);
    }
}
