using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class EquipoService : IEquipoService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;

        public EquipoService(IDataService dataService, IDynamicService dynamicService)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
        }

        public async Task<Equipo> CreateAsync(Equipo equipo)
        {
            try
            {
                // Validar que el usuario no tenga ya un equipo creado
                var tieneEquipo = await UsuarioTieneEquipoAsync(equipo.CreadorId);
                if (tieneEquipo)
                    throw new InvalidOperationException("El usuario ya tiene un equipo creado. Solo se permite un equipo por usuario.");

                var result = await _dataService.EjecutarProcedimientoAsync<Equipo>("crud_upsert_equipos", equipo);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al crear el equipo: {result.Message}");

                return result.Data.First();
            }
            catch (InvalidOperationException)
            {
                throw; // Re-lanzar excepciones de validación de negocio sin modificar
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el equipo: {ex.Message}");
            }
        }

        public async Task<Equipo> UpdateAsync(int id, Equipo equipo)
        {
            try
            {
                var equipoExistente = await GetByIdAsync(id);
                if (equipoExistente == null)
                    throw new ArgumentException($"No se encontró el equipo con ID: {id}");

                equipo.Id = id;
                equipo.UpdatedAt = DateTime.UtcNow;

                var result = await _dataService.EjecutarProcedimientoAsync<Equipo>("crud_upsert_equipos", equipo);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar el equipo: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el equipo: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var equipoExistente = await GetByIdAsync(id);
                if (equipoExistente == null)
                    throw new Exception($"No se encontró el equipo con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<Equipo>("crud_delete_equipos", new { Id = id });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar el equipo: {result.Message}");

                return true; 
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el equipo: {ex.Message}");
            }
        }

        public async Task<EquipoDto?> GetByIdAsync(int id)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EquipoDto>("crud_select_equipos", new { Id = id });
                return result.Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el equipo: {ex.Message}");
            }
        }

        public async Task<PagedResult<EquipoDto>> GetAllAsync()
        {
            try
            {
                var result = await _dynamicService.ExecuteMethodDynamicAsync<EquipoDto>(new DynamicRequestDto 
                { 
                    EntityType = "equipo_dto", 
                    ProcedureSuffix = "equipos", 
                    Parameters = new { IsActive = true } 
                });
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener los equipos: {ex.Message}");
            }
        }

        public async Task<bool> UsuarioTieneEquipoAsync(int creadorId)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<EquipoDto>(
                    "crud_select_equipos",
                    new { CreadorId = creadorId, IsActive = true }
                );
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al verificar si el usuario tiene equipo: {result.Message}");

                return result.Data.Any();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al verificar si el usuario tiene equipo: {ex.Message}");
            }
        }
    }
}
