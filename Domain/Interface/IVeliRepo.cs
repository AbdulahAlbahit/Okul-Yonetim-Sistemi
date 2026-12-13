using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IVeliRepo
    {
        Task<List<Veli>> GetAllVeliAsync();
        Task<(List<Veli> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, string? search = null);
        Task<Veli?> GetVeliById(int id);
        Task<Veli> UpdateVeli(Veli veli);
        Task<Veli> AddVeli(Veli veli);
        Task<bool> DeleteVeli(int id);
    }
}
