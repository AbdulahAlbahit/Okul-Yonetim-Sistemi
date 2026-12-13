using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IAkademikYilRepo
    {
        Task<List<AkademikYil>> GetAllAsync();
        Task<AkademikYil> GetByIdAsync(int id);
        Task<AkademikYil> GetActiveAsync();
        Task<AkademikYil> AddAsync(AkademikYil akademikYil);
        Task<AkademikYil> SetActiveAsync(int id);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByAdAsync(string ad);
    }
}
