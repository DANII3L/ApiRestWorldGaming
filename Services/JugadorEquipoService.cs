using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class JugadorEquipoService : IJugadorEquipoService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;

        public JugadorEquipoService(IDataService dataService, IDynamicService dynamicService)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
        }

        public async Task<JugadorEquipo> CreateAsync(JugadorEquipo jugadorEquipo)
        {
            try
            {
                // Establecer fecha de unión si no está establecida
                if (jugadorEquipo.FechaUnion == null)
                    jugadorEquipo.FechaUnion = DateTime.UtcNow;

                var result = await _dataService.EjecutarProcedimientoAsync<JugadorEquipo>("crud_upsert_jugador_equipo", jugadorEquipo);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al agregar jugador al equipo: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al agregar jugador al equipo: {ex.Message}");
            }
        }

        public async Task<JugadorEquipo> UpdateAsync(int id, JugadorEquipo jugadorEquipo)
        {
            try
            {
                var jugadorEquipoExistente = await GetByIdAsync(id);
                if (jugadorEquipoExistente == null)
                    throw new ArgumentException($"No se encontró la relación jugador-equipo con ID: {id}");

                jugadorEquipo.Id = id;

                var result = await _dataService.EjecutarProcedimientoAsync<JugadorEquipo>("crud_upsert_jugador_equipo", jugadorEquipo);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar la relación jugador-equipo: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar la relación jugador-equipo: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var jugadorEquipoExistente = await GetByIdAsync(id);
                if (jugadorEquipoExistente == null)
                    throw new Exception($"No se encontró la relación jugador-equipo con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<JugadorEquipo>("crud_delete_jugador_equipo", new { Id = id });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar la relación jugador-equipo: {result.Message}");

                return true; 
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar la relación jugador-equipo: {ex.Message}");
            }
        }

        public async Task<JugadorEquipoDto?> GetByIdAsync(int id)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<JugadorEquipoDto>("crud_select_jugador_equipo", new { Id = id });
                return result.Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la relación jugador-equipo: {ex.Message}");
            }
        }

        public async Task<PagedResult<JugadorEquipoDto>> GetAllAsync()
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<JugadorEquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "jugador_equipo_dto", 
                    ProcedureSuffix = "jugador_equipo", 
                    Parameters = new { IsActive = true } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las relaciones jugador-equipo: {ex.Message}");
            }
        }

        public async Task<PagedResult<JugadorEquipoDto>> GetByEquipoIdAsync(int equipoId)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<JugadorEquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "jugador_equipo_dto", 
                    ProcedureSuffix = "jugador_equipo", 
                    Parameters = new { EquipoId = equipoId, IsActive = true } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener jugadores del equipo: {ex.Message}");
            }
        }

        public async Task<PagedResult<JugadorEquipoDto>> GetByUsuarioIdAsync(int usuarioId)
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<JugadorEquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "jugador_equipo_dto", 
                    ProcedureSuffix = "jugador_equipo", 
                    Parameters = new { UsuarioId = usuarioId, IsActive = true } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener equipos del jugador: {ex.Message}");
            }
        }

        public async Task<bool> RemoveJugadorFromEquipoAsync(int usuarioId, int equipoId)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<JugadorEquipo>("crud_delete_jugador_equipo_by_user_team", new { UsuarioId = usuarioId, EquipoId = equipoId });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al remover jugador del equipo: {result.Message}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al remover jugador del equipo: {ex.Message}");
            }
        }

        public async Task<bool> SetCapitanAsync(int id, bool esCapitan)
        {
            try
            {
                var jugadorEquipo = await GetByIdAsync(id);
                if (jugadorEquipo == null)
                    throw new ArgumentException($"No se encontró la relación jugador-equipo con ID: {id}");

                var jugadorEquipoModel = new JugadorEquipo
                {
                    Id = id,
                    UsuarioId = jugadorEquipo.UsuarioId,
                    EquipoId = jugadorEquipo.EquipoId,
                    EsCapitan = esCapitan,
                    EsTitular = jugadorEquipo.EsTitular,
                    FechaUnion = jugadorEquipo.FechaUnion,
                    IsActive = jugadorEquipo.IsActive
                };

                await UpdateAsync(id, jugadorEquipoModel);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al establecer capitán: {ex.Message}");
            }
        }

        public async Task<bool> SetTitularAsync(int id, bool esTitular)
        {
            try
            {
                var jugadorEquipo = await GetByIdAsync(id);
                if (jugadorEquipo == null)
                    throw new ArgumentException($"No se encontró la relación jugador-equipo con ID: {id}");

                var jugadorEquipoModel = new JugadorEquipo
                {
                    Id = id,
                    UsuarioId = jugadorEquipo.UsuarioId,
                    EquipoId = jugadorEquipo.EquipoId,
                    EsCapitan = jugadorEquipo.EsCapitan,
                    EsTitular = esTitular,
                    FechaUnion = jugadorEquipo.FechaUnion,
                    IsActive = jugadorEquipo.IsActive
                };

                await UpdateAsync(id, jugadorEquipoModel);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al establecer titular: {ex.Message}");
            }
        }
    }
}

