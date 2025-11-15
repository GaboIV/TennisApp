using TennisApp.Application.DTOs;

namespace TennisApp.Application.Interfaces
{
    public interface IPlayerService
    {
        Task<IEnumerable<PlayerDto>> GetAllPlayersAsync();
        Task<PlayerDto?> GetPlayerByIdAsync(Guid id);
        Task<PlayerDto> CreatePlayerAsync(PlayerDto playerDto);
        Task UpdatePlayerAsync(PlayerDto playerDto);
        Task DeletePlayerAsync(Guid id);
    }
}