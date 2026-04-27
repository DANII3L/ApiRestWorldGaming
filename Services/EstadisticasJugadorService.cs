using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class EstadisticasJugadorService : IEstadisticasJugadorService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;

        public EstadisticasJugadorService(IDataService dataService, IDynamicService dynamicService)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
        }

        public async Task<EstadisticasJugador> CreateAsync(EstadisticasJugador estadisticas)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasJugador>("crud_upsert_estadisticas_jugador", estadisticas);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al crear las estadísticas del jugador: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear las estadísticas del jugador: {ex.Message}");
            }
        }

        public async Task<EstadisticasJugador> UpdateAsync(int id, EstadisticasJugador estadisticas)
        {
            try
            {
                var estadisticasExistentes = await GetByIdAsync(id);
                if (estadisticasExistentes == null)
                    throw new ArgumentException($"No se encontraron estadísticas con ID: {id}");

                estadisticas.Id = id;

                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasJugador>("crud_upsert_estadisticas_jugador", estadisticas);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar las estadísticas del jugador: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar las estadísticas del jugador: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var estadisticasExistentes = await GetByIdAsync(id);
                if (estadisticasExistentes == null)
                    throw new Exception($"No se encontraron estadísticas con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasJugador>("crud_delete_estadisticas_jugador", new { Id = id });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar las estadísticas del jugador: {result.Message}");

                return true; 
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar las estadísticas del jugador: {ex.Message}");
            }
        }

        public async Task<EstadisticasJugadorDto?> GetByIdAsync(int id)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasJugadorDto>("crud_select_estadisticas_jugador", new { Id = id });
                return result.Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las estadísticas del jugador: {ex.Message}");
            }
        }

        public async Task<EstadisticasJugadorDto?> GetByUsuarioIdAsync(int usuarioId)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EstadisticasJugadorDto>("crud_select_estadisticas_jugador", new { UsuarioId = usuarioId });
                return result.Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las estadísticas del jugador: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasJugadorDto>> GetAllAsync()
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasJugadorDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_jugador_dto", 
                    ProcedureSuffix = "estadisticas_jugador"
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las estadísticas de jugadores: {ex.Message}");
            }
        }

        public async Task<EstadisticasJugador> UpdateStatsAsync(int usuarioId, int kills, int deaths, int assists, bool won)
        {
            try
            {
                var estadisticas = await GetByUsuarioIdAsync(usuarioId);
                if (estadisticas == null)
                {
                    // Crear nuevas estadísticas si no existen
                    var nuevasEstadisticas = new EstadisticasJugador
                    {
                        UsuarioId = usuarioId,
                        Kills = kills,
                        Deaths = deaths,
                        Assists = assists,
                        GamesPlayed = 1,
                        WinRate = won ? 100 : 0,
                        Streak = won ? 1 : 0
                    };
                    return await CreateAsync(nuevasEstadisticas);
                }

                // Actualizar estadísticas existentes
                var estadisticasModel = new EstadisticasJugador
                {
                    Id = estadisticas.Id,
                    UsuarioId = usuarioId,
                    Kills = estadisticas.Kills + kills,
                    Deaths = estadisticas.Deaths + deaths,
                    Assists = estadisticas.Assists + assists,
                    GamesPlayed = estadisticas.GamesPlayed + 1,
                    BestGame = estadisticas.BestGame,
                    Streak = won ? (estadisticas.Streak > 0 ? estadisticas.Streak + 1 : 1) : 0,
                    Tier = estadisticas.Tier,
                    Points = estadisticas.Points,
                    Level = estadisticas.Level,
                    Experience = estadisticas.Experience,
                    ExperienceToNext = estadisticas.ExperienceToNext,
                    TotalPoints = estadisticas.TotalPoints
                };

                // Calcular nuevo WinRate
                var totalWins = (estadisticas.WinRate * estadisticas.GamesPlayed / 100) + (won ? 1 : 0);
                estadisticasModel.WinRate = Math.Round((decimal)totalWins / estadisticasModel.GamesPlayed * 100, 2);

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar estadísticas del jugador: {ex.Message}");
            }
        }

        public async Task<EstadisticasJugador> AddExperienceAsync(int usuarioId, int experience)
        {
            try
            {
                var estadisticas = await GetByUsuarioIdAsync(usuarioId);
                if (estadisticas == null)
                    throw new ArgumentException($"No se encontraron estadísticas para el usuario {usuarioId}");

                var nuevaExperiencia = estadisticas.Experience + experience;
                var nuevoNivel = estadisticas.Level;
                var experienciaParaSiguiente = estadisticas.ExperienceToNext;

                // Calcular si subió de nivel
                while (nuevaExperiencia >= experienciaParaSiguiente)
                {
                    nuevaExperiencia -= experienciaParaSiguiente;
                    nuevoNivel++;
                    experienciaParaSiguiente = nuevoNivel * 100; // Fórmula simple: nivel * 100
                }

                var estadisticasModel = new EstadisticasJugador
                {
                    Id = estadisticas.Id,
                    UsuarioId = usuarioId,
                    Kills = estadisticas.Kills,
                    Deaths = estadisticas.Deaths,
                    Assists = estadisticas.Assists,
                    WinRate = estadisticas.WinRate,
                    GamesPlayed = estadisticas.GamesPlayed,
                    BestGame = estadisticas.BestGame,
                    Streak = estadisticas.Streak,
                    Tier = estadisticas.Tier,
                    Points = estadisticas.Points,
                    Level = nuevoNivel,
                    Experience = nuevaExperiencia,
                    ExperienceToNext = experienciaParaSiguiente,
                    TotalPoints = estadisticas.TotalPoints
                };

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al agregar experiencia al jugador: {ex.Message}");
            }
        }

        public async Task<EstadisticasJugador> UpdateTierAsync(int usuarioId, string tier)
        {
            try
            {
                var estadisticas = await GetByUsuarioIdAsync(usuarioId);
                if (estadisticas == null)
                    throw new ArgumentException($"No se encontraron estadísticas para el usuario {usuarioId}");

                var estadisticasModel = new EstadisticasJugador
                {
                    Id = estadisticas.Id,
                    UsuarioId = usuarioId,
                    Kills = estadisticas.Kills,
                    Deaths = estadisticas.Deaths,
                    Assists = estadisticas.Assists,
                    WinRate = estadisticas.WinRate,
                    GamesPlayed = estadisticas.GamesPlayed,
                    BestGame = estadisticas.BestGame,
                    Streak = estadisticas.Streak,
                    Tier = tier,
                    Points = estadisticas.Points,
                    Level = estadisticas.Level,
                    Experience = estadisticas.Experience,
                    ExperienceToNext = estadisticas.ExperienceToNext,
                    TotalPoints = estadisticas.TotalPoints
                };

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar tier del jugador: {ex.Message}");
            }
        }

        public async Task<EstadisticasJugador> UpdateBestGameAsync(int usuarioId, string bestGame)
        {
            try
            {
                var estadisticas = await GetByUsuarioIdAsync(usuarioId);
                if (estadisticas == null)
                    throw new ArgumentException($"No se encontraron estadísticas para el usuario {usuarioId}");

                var estadisticasModel = new EstadisticasJugador
                {
                    Id = estadisticas.Id,
                    UsuarioId = usuarioId,
                    Kills = estadisticas.Kills,
                    Deaths = estadisticas.Deaths,
                    Assists = estadisticas.Assists,
                    WinRate = estadisticas.WinRate,
                    GamesPlayed = estadisticas.GamesPlayed,
                    BestGame = bestGame,
                    Streak = estadisticas.Streak,
                    Tier = estadisticas.Tier,
                    Points = estadisticas.Points,
                    Level = estadisticas.Level,
                    Experience = estadisticas.Experience,
                    ExperienceToNext = estadisticas.ExperienceToNext,
                    TotalPoints = estadisticas.TotalPoints
                };

                return await UpdateAsync(estadisticas.Id, estadisticasModel);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar mejor juego del jugador: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasJugadorDto>> GetTopPlayersByTierAsync(string tier)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasJugadorDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_jugador_dto", 
                    ProcedureSuffix = "estadisticas_jugador_by_tier", 
                    Parameters = new { Tier = tier } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener top jugadores por tier: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasJugadorDto>> GetTopPlayersByWinRateAsync(int limit = 10)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasJugadorDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_jugador_dto", 
                    ProcedureSuffix = "estadisticas_jugador_top_winrate", 
                    Parameters = new { Limit = limit } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener top jugadores por win rate: {ex.Message}");
            }
        }

        public async Task<PagedResult<EstadisticasJugadorDto>> GetTopPlayersByPointsAsync(int limit = 10)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EstadisticasJugadorDto>(new DynamicRequestDto 
                { 
                    EntityType = "estadisticas_jugador_dto", 
                    ProcedureSuffix = "estadisticas_jugador_top_points", 
                    Parameters = new { Limit = limit } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener top jugadores por puntos: {ex.Message}");
            }
        }
    }
}
