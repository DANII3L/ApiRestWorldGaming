using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class CategoriasJuegosService : ICategoriasJuegosService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;

        public CategoriasJuegosService(IDataService dataService, IDynamicService dynamicService)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
        }

        public async Task<CategoriasJuegos> CreateAsync(CategoriasJuegos categoria)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<CategoriasJuegos>("crud_upsert_categorias_juegos", categoria);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al crear la categoría: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear la categoría: {ex.Message}");
            }
        }

        public async Task<CategoriasJuegos> UpdateAsync(int id, CategoriasJuegos categoria)
        {
            try
            {
                var categoriaExistente = await GetByIdAsync(id);
                if (categoriaExistente == null)
                    throw new ArgumentException($"No se encontró la categoría con ID: {id}");

                categoria.Id = id;

                var result = await _dataService.EjecutarProcedimientoAsync<CategoriasJuegos>("crud_upsert_categorias_juegos", categoria);
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar la categoría: {result.Message}");

                return result.Data.First();

            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar la categoría: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var categoriaExistente = await GetByIdAsync(id);
                if (categoriaExistente == null)
                    throw new Exception($"No se encontró la categoría con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<CategoriasJuegos>("crud_delete_categorias_juegos", new { Id = id });
                
                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar la categoría: {result.Message}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar la categoría: {ex.Message}");
            }
        }

        public async Task<CategoriasJuegos?> GetByIdAsync(int id)
        {
            var result = await _dynamicService.ExecuteMethodDynamicAsync<CategoriasJuegos>(new DynamicRequestDto { EntityType = "categorias_juegos", Parameters = new { Id = id } });
            return result.ListFind.FirstOrDefault();
        }

        public async Task<PagedResult<CategoriasJuegos>> GetAllAsync()
        {
            var result = await _dynamicService.ExecuteMethodDynamicAsync<CategoriasJuegos>(new DynamicRequestDto { EntityType = "categorias_juegos" });
            return result;
        }
    }
}
