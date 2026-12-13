using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IMufredatRepo
    {
        Task<List<Mufredat>> GetAllAsync(int? akademikYilId = null, int? seviye = null, string? alan = null);
        Task<Mufredat?> GetByIdAsync(int id);
        Task<Mufredat?> GetByKeyAsync(int akademikYilId, int seviye, string alan, int dersId);
        Task<Mufredat> AddAsync(Mufredat mufredat);
        Task<Mufredat> UpdateAsync(Mufredat mufredat);
        Task<bool> DeleteAsync(int id);
    }
}

