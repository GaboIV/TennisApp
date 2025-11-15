using TennisApp.Domain.Entities;

namespace TennisApp.Domain.Interfaces
{
    public interface IPlayerRepository
    {
        Task<IEnumerable<Player>> GetAllAsync();
        Task<Player?> GetByIdAsync(Guid id);
        Task<Player> AddAsync(Player player);
        Task UpdateAsync(Player player);
        Task DeleteAsync(Guid id);
    }
}