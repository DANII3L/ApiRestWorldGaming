using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class JuegosService : IJuegosService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;
        private readonly IPaletasJuegoService _paletasJuegoService;

        public JuegosService(IDataService dataService, IDynamicService dynamicService, IPaletasJuegoService paletasJuegoService)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
            _paletasJuegoService = paletasJuegoService;
        }

        public async Task<Juegos> CreateAsync(Juegos juego)
        {
            try
            {
                await _paletasJuegoService.CreateAsync(juego.PaletasJuego);

                var result = await _dataService.EjecutarProcedimientoAsync<Juegos>("crud_upsert_juegos", juego);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al crear el juego: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el juego: {ex.Message}");
            }
        }

        public async Task<Juegos> UpdateAsync(int id, Juegos juego)
        {
            try
            {
                var juegoExistente = await GetByIdAsync(id);
                if (juegoExistente == null)
                    throw new ArgumentException($"No se encontró el juego con ID: {id}");

                juego.Id = id;
                juego.CreatedAt = juegoExistente.CreatedAt;

                var result = await _dataService.EjecutarProcedimientoAsync<Juegos>("crud_upsert_juegos", juego);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar el juego: {result.Message}");

                return result.Data.First();

            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el juego: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var juegoExistente = await GetByIdAsync(id);
                if (juegoExistente == null)
                    throw new Exception($"No se encontró el juego con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<Juegos>("crud_delete_juegos", new { Id = id });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar el juego: {result.Message}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el juego: {ex.Message}");
            }
        }

        public async Task<Juegos?> GetByIdAsync(int id)
        {
            var result = await _dynamicService.ExecuteMethodDynamicAsync<Juegos>(new DynamicRequestDto { EntityType = "juegos", Parameters = new { Id = id } });
            return result.ListFind.FirstOrDefault();
        }

    }
}
