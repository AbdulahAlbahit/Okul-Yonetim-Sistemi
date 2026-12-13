using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IDonemRepo
    {
        Task<List<Donem>> GetAllAsync();
        Task<List<Donem>> GetByAkademikYilIdAsync(int akademikYilId);
        Task<Donem> GetByIdAsync(int id);
        Task<Donem> GetActiveAsync();
        Task<Donem> AddAsync(Donem donem);
        Task<Donem> SetActiveAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
