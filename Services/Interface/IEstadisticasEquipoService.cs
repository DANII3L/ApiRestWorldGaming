using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IEstadisticasEquipoService
    {
        Task<PagedResult<EstadisticasEquipoDto>> GetAllAsync();
        Task<EstadisticasEquipoDto?> GetByIdAsync(int id);
        Task<EstadisticasEquipoDto?> GetByEquipoIdAsync(int equipoId);
        Task<EstadisticasEquipo> CreateAsync(EstadisticasEquipo estadisticas);
        Task<EstadisticasEquipo> UpdateAsync(int id, EstadisticasEquipo estadisticas);
        Task<bool> DeleteAsync(int id);
        Task<EstadisticasEquipo> UpdateMatchResultAsync(int equipoId, bool won);
        Task<EstadisticasEquipo> UpdateTierAsync(int equipoId, string tier);
        Task<EstadisticasEquipo> UpdateRankAsync(int equipoId, string rank);
        Task<EstadisticasEquipo> AddPointsAsync(int equipoId, int points);
        Task<PagedResult<EstadisticasEquipoDto>> GetTopTeamsByTierAsync(string tier);
        Task<PagedResult<EstadisticasEquipoDto>> GetTopTeamsByWinRateAsync(int limit = 10);
        Task<PagedResult<EstadisticasEquipoDto>> GetTopTeamsByPointsAsync(int limit = 10);
        Task<decimal> CalculateWinRateAsync(int equipoId);
    }
}





