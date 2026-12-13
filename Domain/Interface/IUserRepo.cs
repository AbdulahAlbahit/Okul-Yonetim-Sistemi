using Domain.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IUserRepo
    {
        Task<User> GetByGirisNoAsync(string girisNo);
        Task<User> GetByIdAsync(int id);
        Task<User> GetByOgrenciIdAsync(int ogrenciId);
        Task<User> GetByPersonelIdAsync(int personelId);
        Task<List<User>> GetByOgrenciIdsAsync(List<int> ogrenciIds);
        Task<User> AddAsync(User user);
        Task<User> AddWithoutSaveAsync(User user);
        Task UpdateAsync(User user);
        Task<bool> GirisNoExistsAsync(string girisNo);
        Task DeleteByOgrenciIdAsync(int ogrenciId);
        Task DeleteByPersonelIdAsync(int personelId);
    }
}
