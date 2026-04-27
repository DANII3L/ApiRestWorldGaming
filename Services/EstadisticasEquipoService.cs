using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class EstadisticasEquipoService : IEstadisticasEquipoService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;

        public EstadisticasEquipoService(IDataService dataService, IDynamicService dynamicService)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
        }

        public async Task<EstadisticasEquipo> CreateAsync(EstadisticasEquipo estadisticas)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasEquipo>("crud_upsert_estadisticas_equipo", estadisticas);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al crear las estadísticas del equipo: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear las estadísticas del equipo: {ex.Message}");
            }
        }

        public async Task<EstadisticasEquipo> UpdateAsync(int id, EstadisticasEquipo estadisticas)
        {
            try
            {
                var estadisticasExistentes = await GetByIdAsync(id);
                if (estadisticasExistentes == null)
                    throw new ArgumentException($"No se encontraron estadísticas con ID: {id}");

                estadisticas.Id = id;

                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasEquipo>("crud_upsert_estadisticas_equipo", estadisticas);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar las estadísticas del equipo: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar las estadísticas del equipo: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var estadisticasExistentes = await GetByIdAsync(id);
                if (estadisticasExistentes == null)
                    throw new Exception($"No se encontraron estadísticas con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasEquipo>("crud_delete_estadisticas_equipo", new { Id = id });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar las estadísticas del equipo: {result.Message}");

                return true; 
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar las estadísticas del equipo: {ex.Message}");
            }
        }

        public async Task<EstadisticasEquipoDto?> GetByIdAsync(int id)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasEquipoDto>("crud_select_estadisticas_equipo", new { Id = id });
                return result.Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las estadísticas del equipo: {ex.Message}");
            }
        }

        public async Task<EstadisticasEquipoDto?> GetByEquipoIdAsync(int equipoId)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasEquipoDto>("crud_select_estadisticas_equipo", new { EquipoId = equipoId });
                return result.Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las estadísticas del equipo: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasEquipoDto>> GetAllAsync()
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasEquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_equipo_dto", 
                    ProcedureSuffix = "estadisticas_equipo"
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las estadísticas de equipos: {ex.Message}");
            }
        }

        public async Task<EstadisticasEquipo> UpdateMatchResultAsync(int equipoId, bool won)
        {
            try
            {
                var estadisticas = await GetByEquipoIdAsync(equipoId);
                if (estadisticas == null)
                {
                    // Crear nuevas estadísticas si no existen
                    var nuevasEstadisticas = new EstadisticasEquipo
                    {
                        EquipoId = equipoId,
                        TotalMatches = 1,
                        Wins = won ? 1 : 0,
                        Losses = won ? 0 : 1,
                        Tier = "bronze",
                        Points = 0
                    };
                    return await CreateAsync(nuevasEstadisticas);
                }

                // Actualizar estadísticas existentes
                var estadisticasModel = new EstadisticasEquipo
                {
                    Id = estadisticas.Id,
                    EquipoId = equipoId,
                    TotalMatches = estadisticas.TotalMatches + 1,
                    Wins = estadisticas.Wins + (won ? 1 : 0),
                    Losses = estadisticas.Losses + (won ? 0 : 1),
                    Rank = estadisticas.Rank,
                    Tier = estadisticas.Tier,
                    Points = estadisticas.Points
                };

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar resultado de partida del equipo: {ex.Message}");
            }
        }

        public async Task<EstadisticasEquipo> UpdateTierAsync(int equipoId, string tier)
        {
            try
            {
                var estadisticas = await GetByEquipoIdAsync(equipoId);
                if (estadisticas == null)
                    throw new ArgumentException($"No se encontraron estadísticas para el equipo {equipoId}");

                var estadisticasModel = new EstadisticasEquipo
                {
                    Id = estadisticas.Id,
                    EquipoId = equipoId,
                    TotalMatches = estadisticas.TotalMatches,
                    Wins = estadisticas.Wins,
                    Losses = estadisticas.Losses,
                    Rank = estadisticas.Rank,
                    Tier = tier,
                    Points = estadisticas.Points
                };

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar tier del equipo: {ex.Message}");
            }
        }

        public async Task<EstadisticasEquipo> UpdateRankAsync(int equipoId, string rank)
        {
            try
            {
                var estadisticas = await GetByEquipoIdAsync(equipoId);
                if (estadisticas == null)
                    throw new ArgumentException($"No se encontraron estadísticas para el equipo {equipoId}");

                var estadisticasModel = new EstadisticasEquipo
                {
                    Id = estadisticas.Id,
                    EquipoId = equipoId,
                    TotalMatches = estadisticas.TotalMatches,
                    Wins = estadisticas.Wins,
                    Losses = estadisticas.Losses,
                    Rank = rank,
                    Tier = estadisticas.Tier,
                    Points = estadisticas.Points
                };

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar rank del equipo: {ex.Message}");
            }
        }

        public async Task<EstadisticasEquipo> AddPointsAsync(int equipoId, int points)
        {
            try
            {
                var estadisticas = await GetByEquipoIdAsync(equipoId);
                if (estadisticas == null)
                    throw new ArgumentException($"No se encontraron estadísticas para el equipo {equipoId}");

                var estadisticasModel = new EstadisticasEquipo
                {
                    Id = estadisticas.Id,
                    EquipoId = equipoId,
                    TotalMatches = estadisticas.TotalMatches,
                    Wins = estadisticas.Wins,
                    Losses = estadisticas.Losses,
                    Rank = estadisticas.Rank,
                    Tier = estadisticas.Tier,
                    Points = estadisticas.Points + points
                };

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al agregar puntos al equipo: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasEquipoDto>> GetTopTeamsByTierAsync(string tier)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasEquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_equipo_dto", 
                    ProcedureSuffix = "estadisticas_equipo_by_tier", 
                    Parameters = new { Tier = tier } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener top equipos por tier: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasEquipoDto>> GetTopTeamsByWinRateAsync(int limit = 10)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasEquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_equipo_dto", 
                    ProcedureSuffix = "estadisticas_equipo_top_winrate", 
                    Parameters = new { Limit = limit } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener top equipos por win rate: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasEquipoDto>> GetTopTeamsByPointsAsync(int limit = 10)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasEquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_equipo_dto", 
                    ProcedureSuffix = "estadisticas_equipo_top_points", 
                    Parameters = new { Limit = limit } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener top equipos por puntos: {ex.Message}");
            }
        }

        public async Task<decimal> CalculateWinRateAsync(int equipoId)
        {
            try
            {
                var estadisticas = await GetByEquipoIdAsync(equipoId);
                if (estadisticas == null || estadisticas.TotalMatches == 0)
                    return 0;

                return Math.Round((decimal)estadisticas.Wins / estadisticas.TotalMatches * 100, 2);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al calcular win rate del equipo: {ex.Message}");
            }
        }
    }
}









