using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Validators;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadisticasEquipoController : BaseApiController
    {
        private readonly IEstadisticasEquipoService _estadisticasEquipoService;
        private readonly ILogger<EstadisticasEquipoController> _logger;

        public EstadisticasEquipoController(IEstadisticasEquipoService estadisticasEquipoService, ILogger<EstadisticasEquipoController> logger)
        {
            _estadisticasEquipoService = estadisticasEquipoService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las estadísticas de equipos
        /// </summary>
        /// <returns>Lista de estadísticas de equipos</returns>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAllEstadisticas()
        {
            try
            {
                var estadisticas = await _estadisticasEquipoService.GetAllAsync();
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = estadisticas,
                    Message = "Estadísticas de equipos obtenidas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de equipos");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene estadísticas de un equipo por ID
        /// </summary>
        /// <param name="id">ID de las estadísticas</param>
        /// <returns>Estadísticas encontradas</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipoDto>>> GetEstadisticasById(int id)
        {
            try
            {
                var estadisticas = await _estadisticasEquipoService.GetByIdAsync(id);
                if (estadisticas == null)
                {
                    return NotFound(new ApiResponse<EstadisticasEquipoDto>
                    {
                        Success = false,
                        Message = "Estadísticas no encontradas"
                    });
                }

                return Ok(new ApiResponse<EstadisticasEquipoDto>
                {
                    Success = true,
                    Data = estadisticas,
                    Message = "Estadísticas obtenidas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas {Id}", id);
                return StatusCode(500, new ApiResponse<EstadisticasEquipoDto>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene estadísticas de un equipo por EquipoId
        /// </summary>
        /// <param name="equipoId">ID del equipo</param>
        /// <returns>Estadísticas del equipo</returns>
        [HttpGet("equipo/{equipoId}")]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipoDto>>> GetEstadisticasByEquipo(int equipoId)
        {
            try
            {
                var estadisticas = await _estadisticasEquipoService.GetByEquipoIdAsync(equipoId);
                if (estadisticas == null)
                {
                    return NotFound(new ApiResponse<EstadisticasEquipoDto>
                    {
                        Success = false,
                        Message = "Estadísticas del equipo no encontradas"
                    });
                }

                return Ok(new ApiResponse<EstadisticasEquipoDto>
                {
                    Success = true,
                    Data = estadisticas,
                    Message = "Estadísticas del equipo obtenidas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas del equipo {EquipoId}", equipoId);
                return StatusCode(500, new ApiResponse<EstadisticasEquipoDto>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Crea nuevas estadísticas para un equipo
        /// </summary>
        /// <param name="estadisticas">Datos de las estadísticas</param>
        /// <returns>Estadísticas creadas</returns>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipo>>> CrearEstadisticas([FromBody] EstadisticasEquipo estadisticas)
        {
            try
            {
                // Validar para creación
                var validationResult = StaticEstadisticasEquipoValidator.ValidateForCreate(estadisticas);
                if (!validationResult.IsValid)
                {
                    var errors = StaticValidator.GetErrors(validationResult);
                    return BadRequest(new ApiResponse<EstadisticasEquipo>
                    {
                        Success = false,
                        Message = $"Datos de entrada inválidos: {string.Join(", ", errors)}"
                    });
                }

                var nuevasEstadisticas = await _estadisticasEquipoService.CreateAsync(estadisticas);

                return Ok(new ApiResponse<EstadisticasEquipo>
                {
                    Success = true,
                    Data = nuevasEstadisticas,
                    Message = "Estadísticas creadas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear estadísticas");
                return StatusCode(500, new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza estadísticas de un equipo
        /// </summary>
        /// <param name="id">ID de las estadísticas</param>
        /// <param name="estadisticas">Datos actualizados</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipo>>> ActualizarEstadisticas(int id, [FromBody] EstadisticasEquipo estadisticas)
        {
            try
            {
                // Validar para actualización
                var validationResult = StaticEstadisticasEquipoValidator.ValidateForUpdate(estadisticas);
                if (!validationResult.IsValid)
                {
                    var errors = StaticValidator.GetErrors(validationResult);
                    return BadRequest(new ApiResponse<EstadisticasEquipo>
                    {
                        Success = false,
                        Message = $"Datos de entrada inválidos: {string.Join(", ", errors)}"
                    });
                }

                var estadisticasActualizadas = await _estadisticasEquipoService.UpdateAsync(id, estadisticas);
                return Ok(new ApiResponse<EstadisticasEquipo>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Estadísticas actualizadas exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estadísticas {Id}", id);
                return StatusCode(500, new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Elimina estadísticas de un equipo
        /// </summary>
        /// <param name="id">ID de las estadísticas</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> EliminarEstadisticas(int id)
        {
            try
            {
                var resultado = await _estadisticasEquipoService.DeleteAsync(id);
                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Data = resultado,
                    Message = "Estadísticas eliminadas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar estadísticas {Id}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza el resultado de una partida para un equipo
        /// </summary>
        /// <param name="equipoId">ID del equipo</param>
        /// <param name="won">Si ganó la partida</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("equipo/{equipoId}/match")]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipo>>> UpdateMatchResult(int equipoId, [FromBody] bool won)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasEquipoService.UpdateMatchResultAsync(equipoId, won);

                return Ok(new ApiResponse<EstadisticasEquipo>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = won ? "Victoria registrada exitosamente" : "Derrota registrada exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar resultado de partida del equipo {EquipoId}", equipoId);
                return StatusCode(500, new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza el tier de un equipo
        /// </summary>
        /// <param name="equipoId">ID del equipo</param>
        /// <param name="tier">Nuevo tier</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("equipo/{equipoId}/tier")]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipo>>> UpdateTier(int equipoId, [FromBody] string tier)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasEquipoService.UpdateTierAsync(equipoId, tier);

                return Ok(new ApiResponse<EstadisticasEquipo>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Tier actualizado exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar tier del equipo {EquipoId}", equipoId);
                return StatusCode(500, new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza el rank de un equipo
        /// </summary>
        /// <param name="equipoId">ID del equipo</param>
        /// <param name="rank">Nuevo rank</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("equipo/{equipoId}/rank")]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipo>>> UpdateRank(int equipoId, [FromBody] string rank)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasEquipoService.UpdateRankAsync(equipoId, rank);

                return Ok(new ApiResponse<EstadisticasEquipo>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Rank actualizado exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar rank del equipo {EquipoId}", equipoId);
                return StatusCode(500, new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Agrega puntos a un equipo
        /// </summary>
        /// <param name="equipoId">ID del equipo</param>
        /// <param name="points">Puntos a agregar</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("equipo/{equipoId}/points")]
        public async Task<ActionResult<ApiResponse<EstadisticasEquipo>>> AddPoints(int equipoId, [FromBody] int points)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasEquipoService.AddPointsAsync(equipoId, points);

                return Ok(new ApiResponse<EstadisticasEquipo>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Puntos agregados exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar puntos al equipo {EquipoId}", equipoId);
                return StatusCode(500, new ApiResponse<EstadisticasEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Calcula el win rate de un equipo
        /// </summary>
        /// <param name="equipoId">ID del equipo</param>
        /// <returns>Win rate del equipo</returns>
        [HttpGet("equipo/{equipoId}/winrate")]
        public async Task<ActionResult<ApiResponse<decimal>>> GetWinRate(int equipoId)
        {
            try
            {
                var winRate = await _estadisticasEquipoService.CalculateWinRateAsync(equipoId);

                return Ok(new ApiResponse<decimal>
                {
                    Success = true,
                    Data = winRate,
                    Message = "Win rate calculado exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular win rate del equipo {EquipoId}", equipoId);
                return StatusCode(500, new ApiResponse<decimal>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene los mejores equipos por tier
        /// </summary>
        /// <param name="tier">Tier a consultar</param>
        /// <returns>Lista de equipos del tier</returns>
        [HttpGet("top/tier/{tier}")]
        public async Task<ActionResult<ApiResponse<object>>> GetTopTeamsByTier(string tier)
        {
            try
            {
                var equipos = await _estadisticasEquipoService.GetTopTeamsByTierAsync(tier);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = equipos,
                    Message = $"Top equipos del tier {tier} obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener top equipos del tier {Tier}", tier);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene los mejores equipos por win rate
        /// </summary>
        /// <param name="limit">Límite de resultados (default: 10)</param>
        /// <returns>Lista de mejores equipos por win rate</returns>
        [HttpGet("top/winrate")]
        public async Task<ActionResult<ApiResponse<object>>> GetTopTeamsByWinRate([FromQuery] int limit = 10)
        {
            try
            {
                var equipos = await _estadisticasEquipoService.GetTopTeamsByWinRateAsync(limit);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = equipos,
                    Message = $"Top {limit} equipos por win rate obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener top equipos por win rate");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene los mejores equipos por puntos
        /// </summary>
        /// <param name="limit">Límite de resultados (default: 10)</param>
        /// <returns>Lista de mejores equipos por puntos</returns>
        [HttpGet("top/points")]
        public async Task<ActionResult<ApiResponse<object>>> GetTopTeamsByPoints([FromQuery] int limit = 10)
        {
            try
            {
                var equipos = await _estadisticasEquipoService.GetTopTeamsByPointsAsync(limit);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = equipos,
                    Message = $"Top {limit} equipos por puntos obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener top equipos por puntos");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }
}





