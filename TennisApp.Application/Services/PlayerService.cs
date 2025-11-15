using TennisApp.Application.DTOs;
using TennisApp.Application.Interfaces;
using TennisApp.Domain.Entities;
using TennisApp.Domain.Interfaces;

namespace TennisApp.Application.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _playerRepository;

        public PlayerService(IPlayerRepository playerRepository)
        {
            _playerRepository = playerRepository;
        }

        public async Task<IEnumerable<PlayerDto>> GetAllPlayersAsync()
        {
            var players = await _playerRepository.GetAllAsync();
            return players.Select(MapToDto);
        }

        public async Task<PlayerDto?> GetPlayerByIdAsync(Guid id)
        {
            var player = await _playerRepository.GetByIdAsync(id);
            return player != null ? MapToDto(player) : null;
        }

        public async Task<PlayerDto> CreatePlayerAsync(PlayerDto playerDto)
        {
            var player = MapToEntity(playerDto);
            player.Id = Guid.NewGuid();
            var createdPlayer = await _playerRepository.AddAsync(player);
            return MapToDto(createdPlayer);
        }

        public async Task UpdatePlayerAsync(PlayerDto playerDto)
        {
            var player = MapToEntity(playerDto);
            await _playerRepository.UpdateAsync(player);
        }

        public async Task DeletePlayerAsync(Guid id)
        {
            await _playerRepository.DeleteAsync(id);
        }

        private static PlayerDto MapToDto(Player player)
        {
            return new PlayerDto
            {
                Id = player.Id,
                Name = player.Name,
                Country = player.Country,
                BirthDate = player.BirthDate,
                Ranking = player.Ranking,
                IsActive = player.IsActive
            };
        }

        private static Player MapToEntity(PlayerDto playerDto)
        {
            return new Player
            {
                Id = playerDto.Id,
                Name = playerDto.Name,
                Country = playerDto.Country,
                BirthDate = playerDto.BirthDate,
                Ranking = playerDto.Ranking,
                IsActive = playerDto.IsActive
            };
        }
    }
}