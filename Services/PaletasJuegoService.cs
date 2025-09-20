using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class PaletasJuegoService : IPaletasJuegoService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;
        public PaletasJuegoService(IDataService dataService, IDynamicService dynamicService)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
        }

        public async Task<PaletasJuego> CreateAsync(PaletasJuego paleta)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<PaletasJuego>("crud_upsert_paletas_juego", paleta);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al crear la paleta de colores: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear la paleta de colores: {ex.Message}");
            }
        }

        public async Task<bool> CreateAsync(List<PaletasJuego> paletas)
        {
            try
            {
                var result = await _dataService.InsertarDatosMasivamenteAsync<PaletasJuego>("crud_upsert_paletas_juego", paletas);
                if (!result.IsSuccess)
                    throw new Exception($"Error al crear las paletas de colores: {result.Message}");
                
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear la paleta de colores: {ex.Message}");
            }
        }

        public async Task<bool> UpdateAsync(int id, PaletasJuego paletas)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<PaletasJuego>("crud_upsert_paletas_juego", paletas);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar la paleta de colores: {result.Message}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar la paleta de colores: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var paletaExistente = await GetByIdAsync(id);
                if (paletaExistente == null)
                    throw new Exception($"No se encontró la paleta de colores con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<PaletasJuego>("crud_delete_paletas_juego", new { Id = id });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar la paleta de colores: {result.Message}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar la paleta de colores: {ex.Message}");
            }
        }

        public async Task<PaletasJuego?> GetByIdAsync(int id)
        {
            var result = await _dynamicService.ExecuteMethodDynamicAsync<PaletasJuego>(new DynamicRequestDto { EntityType = "paletasjuego", Parameters = new { Id = id } });
            return result.ListFind.FirstOrDefault();
        }

        public async Task<PagedResult<PaletasJuegoResponse>> GetAllAsync()
        {
            var result = await _dynamicService.ExecuteMethodDynamicAsync<PaletasJuegoResponse>(new DynamicRequestDto 
            { 
                EntityType = "paletas_juego_response", 
                ProcedureSuffix = "paletas_juego" 
            });
            return result;
        }
    }
}
