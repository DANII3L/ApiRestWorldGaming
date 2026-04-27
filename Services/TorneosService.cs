using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    public class TorneosService : ITorneosService
    {
        private readonly IDataService _dataService;
        private readonly IDynamicService _dynamicService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TorneosService(IDataService dataService, IDynamicService dynamicService, IHttpContextAccessor httpContextAccessor)
        {
            _dataService = dataService;
            _dynamicService = dynamicService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Torneos> CreateAsync(Torneos torneo)
        {
            try
            {
                torneo.CreadorId = GetCurrentUserId();

                var result = await _dataService.EjecutarProcedimientoAsync<Torneos>("crud_upsert_torneos", torneo);

                if (!result.IsSuccess)
                    throw new Exception($"Error al crear el torneo: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear el torneo: {ex.Message}");
            }
        }

        private string? GetCurrentUserId()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            return httpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }

        public async Task<Torneos> UpdateAsync(Torneos torneo)
        {
            try
            {
                var torneoExistente = await GetByIdAsync(torneo.Id);
                if (torneoExistente == null)
                    throw new ArgumentException($"No se encontró el torneo con ID: {torneo.Id}");

                var result = await _dataService.EjecutarProcedimientoAsync<Torneos>("crud_upsert_torneos", torneo);

                if (!result.IsSuccess)
                    throw new Exception($"Error al actualizar el torneo: {result.Message}");

                return result.Data.First();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el torneo: {ex.Message}");
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var torneoExistente = await GetByIdAsync(id);
                if (torneoExistente == null)
                    throw new Exception($"No se encontró el torneo con ID: {id}");

                var result = await _dataService.EjecutarProcedimientoAsync<Torneos>("crud_delete_torneos", new { Id = id });

                if (!result.IsSuccess)
                    throw new Exception($"Error al eliminar el torneo: {result.Message}");

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el torneo: {ex.Message}");
            }
        }

        public async Task<Torneos?> GetByIdAsync(int id)
        {
            try
            {
                var result = await _dataService.EjecutarProcedimientoAsync<Torneos>("crud_select_torneos", new { Id = id });
                return result.Data.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el torneo por ID: {ex.Message}");
            }
        }

        public async Task<PagedResult<Torneos>> GetAllAsync(bool? IsActive, string? Estado, string? JuegoId, string? Nombre, int? CreadorId)
        {
            var result = await _dynamicService.ExecuteMethodDynamicAsync<Torneos>(new DynamicRequestDto { EntityType = "torneos", ProcedureSuffix = "torneos", Parameters = new { IsActive, Estado, JuegoId, Nombre, CreadorId } });
            return result;
        }
    }
}
