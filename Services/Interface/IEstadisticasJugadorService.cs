using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IEstadisticasJugadorService
    {
        Task<PagedResult<EstadisticasJugadorDto>> GetAllAsync();
        Task<EstadisticasJugadorDto?> GetByIdAsync(int id);
        Task<EstadisticasJugadorDto?> GetByUsuarioIdAsync(int usuarioId);
        Task<EstadisticasJugador> CreateAsync(EstadisticasJugador estadisticas);
        Task<EstadisticasJugador> UpdateAsync(int id, EstadisticasJugador estadisticas);
        Task<bool> DeleteAsync(int id);
        Task<EstadisticasJugador> UpdateStatsAsync(int usuarioId, int kills, int deaths, int assists, bool won);
        Task<EstadisticasJugador> AddExperienceAsync(int usuarioId, int experience);
        Task<EstadisticasJugador> UpdateTierAsync(int usuarioId, string tier);
        Task<EstadisticasJugador> UpdateBestGameAsync(int usuarioId, string bestGame);
        Task<PagedResult<EstadisticasJugadorDto>> GetTopPlayersByTierAsync(string tier);
        Task<PagedResult<EstadisticasJugadorDto>> GetTopPlayersByWinRateAsync(int limit = 10);
        Task<PagedResult<EstadisticasJugadorDto>> GetTopPlayersByPointsAsync(int limit = 10);
    }
}

