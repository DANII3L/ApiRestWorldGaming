using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Validators;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadisticasJugadorController : BaseApiController
    {
        private readonly IEstadisticasJugadorService _estadisticasJugadorService;
        private readonly ILogger<EstadisticasJugadorController> _logger;

        public EstadisticasJugadorController(IEstadisticasJugadorService estadisticasJugadorService, ILogger<EstadisticasJugadorController> logger)
        {
            _estadisticasJugadorService = estadisticasJugadorService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las estadísticas de jugadores
        /// </summary>
        /// <returns>Lista de estadísticas de jugadores</returns>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAllEstadisticas()
        {
            try
            {
                var estadisticas = await _estadisticasJugadorService.GetAllAsync();
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = estadisticas,
                    Message = "Estadísticas de jugadores obtenidas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de jugadores");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene estadísticas de un jugador por ID
        /// </summary>
        /// <param name="id">ID de las estadísticas</param>
        /// <returns>Estadísticas encontradas</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<EstadisticasJugadorDto>>> GetEstadisticasById(int id)
        {
            try
            {
                var estadisticas = await _estadisticasJugadorService.GetByIdAsync(id);
                if (estadisticas == null)
                {
                    return NotFound(new ApiResponse<EstadisticasJugadorDto>
                    {
                        Success = false,
                        Message = "Estadísticas no encontradas"
                    });
                }

                return Ok(new ApiResponse<EstadisticasJugadorDto>
                {
                    Success = true,
                    Data = estadisticas,
                    Message = "Estadísticas obtenidas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas {Id}", id);
                return StatusCode(500, new ApiResponse<EstadisticasJugadorDto>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene estadísticas de un jugador por UsuarioId
        /// </summary>
        /// <param name="usuarioId">ID del usuario</param>
        /// <returns>Estadísticas del jugador</returns>
        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<ApiResponse<EstadisticasJugadorDto>>> GetEstadisticasByUsuario(int usuarioId)
        {
            try
            {
                var estadisticas = await _estadisticasJugadorService.GetByUsuarioIdAsync(usuarioId);
                if (estadisticas == null)
                {
                    return NotFound(new ApiResponse<EstadisticasJugadorDto>
                    {
                        Success = false,
                        Message = "Estadísticas del jugador no encontradas"
                    });
                }

                return Ok(new ApiResponse<EstadisticasJugadorDto>
                {
                    Success = true,
                    Data = estadisticas,
                    Message = "Estadísticas del jugador obtenidas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas del usuario {UsuarioId}", usuarioId);
                return StatusCode(500, new ApiResponse<EstadisticasJugadorDto>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Crea nuevas estadísticas para un jugador
        /// </summary>
        /// <param name="estadisticas">Datos de las estadísticas</param>
        /// <returns>Estadísticas creadas</returns>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<EstadisticasJugador>>> CrearEstadisticas([FromBody] EstadisticasJugador estadisticas)
        {
            try
            {
                // // Validar para creación
                // var validationResult = StaticValidator.ValidateForCreate(estadisticas, ValidatorService.ConfigureCreateRules);
                // if (!validationResult.IsValid)
                // {
                //     var errors = StaticValidator.GetErrors(validationResult);
                //     return BadRequest(new ApiResponse<EstadisticasJugador>
                //     {
                //         Success = false,
                //         Message = $"Datos de entrada inválidos: {string.Join(", ", errors)}"
                //     });
                // }

                var nuevasEstadisticas = await _estadisticasJugadorService.CreateAsync(estadisticas);

                return Ok(new ApiResponse<EstadisticasJugador>
                {
                    Success = true,
                    Data = nuevasEstadisticas,
                    Message = "Estadísticas creadas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear estadísticas");
                return StatusCode(500, new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza estadísticas de un jugador
        /// </summary>
        /// <param name="id">ID de las estadísticas</param>
        /// <param name="estadisticas">Datos actualizados</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<EstadisticasJugador>>> ActualizarEstadisticas(int id, [FromBody] EstadisticasJugador estadisticas)
        {
            try
            {
                // Validar para actualización
                // var validationResult = StaticValidator.ValidateForUpdate(estadisticas, ValidatorService.ValidateForUpdate);
                // if (!validationResult.IsValid)
                // {
                //     var errors = StaticValidator.GetErrors(validationResult);
                //     return BadRequest(new ApiResponse<EstadisticasJugador>
                //     {
                //         Success = false,
                //         Message = $"Datos de entrada inválidos: {string.Join(", ", errors)}"
                //     });
                // }

                var estadisticasActualizadas = await _estadisticasJugadorService.UpdateAsync(id, estadisticas);
                return Ok(new ApiResponse<EstadisticasJugador>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Estadísticas actualizadas exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estadísticas {Id}", id);
                return StatusCode(500, new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Elimina estadísticas de un jugador
        /// </summary>
        /// <param name="id">ID de las estadísticas</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> EliminarEstadisticas(int id)
        {
            try
            {
                var resultado = await _estadisticasJugadorService.DeleteAsync(id);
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
        /// Actualiza estadísticas de un jugador después de una partida
        /// </summary>
        /// <param name="usuarioId">ID del usuario</param>
        /// <param name="kills">Número de kills</param>
        /// <param name="deaths">Número de deaths</param>
        /// <param name="assists">Número de assists</param>
        /// <param name="won">Si ganó la partida</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("usuario/{usuarioId}/stats")]
        public async Task<ActionResult<ApiResponse<EstadisticasJugador>>> UpdateStats(int usuarioId, [FromBody] UpdateStatsRequest request)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasJugadorService.UpdateStatsAsync(
                    usuarioId, 
                    request.Kills, 
                    request.Deaths, 
                    request.Assists, 
                    request.Won
                );

                return Ok(new ApiResponse<EstadisticasJugador>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Estadísticas actualizadas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estadísticas del usuario {UsuarioId}", usuarioId);
                return StatusCode(500, new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Agrega experiencia a un jugador
        /// </summary>
        /// <param name="usuarioId">ID del usuario</param>
        /// <param name="experience">Experiencia a agregar</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("usuario/{usuarioId}/experience")]
        public async Task<ActionResult<ApiResponse<EstadisticasJugador>>> AddExperience(int usuarioId, [FromBody] int experience)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasJugadorService.AddExperienceAsync(usuarioId, experience);

                return Ok(new ApiResponse<EstadisticasJugador>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Experiencia agregada exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar experiencia al usuario {UsuarioId}", usuarioId);
                return StatusCode(500, new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza el tier de un jugador
        /// </summary>
        /// <param name="usuarioId">ID del usuario</param>
        /// <param name="tier">Nuevo tier</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("usuario/{usuarioId}/tier")]
        public async Task<ActionResult<ApiResponse<EstadisticasJugador>>> UpdateTier(int usuarioId, [FromBody] string tier)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasJugadorService.UpdateTierAsync(usuarioId, tier);

                return Ok(new ApiResponse<EstadisticasJugador>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Tier actualizado exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar tier del usuario {UsuarioId}", usuarioId);
                return StatusCode(500, new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza el mejor juego de un jugador
        /// </summary>
        /// <param name="usuarioId">ID del usuario</param>
        /// <param name="bestGame">Mejor juego</param>
        /// <returns>Estadísticas actualizadas</returns>
        [HttpPut("usuario/{usuarioId}/bestgame")]
        public async Task<ActionResult<ApiResponse<EstadisticasJugador>>> UpdateBestGame(int usuarioId, [FromBody] string bestGame)
        {
            try
            {
                var estadisticasActualizadas = await _estadisticasJugadorService.UpdateBestGameAsync(usuarioId, bestGame);

                return Ok(new ApiResponse<EstadisticasJugador>
                {
                    Success = true,
                    Data = estadisticasActualizadas,
                    Message = "Mejor juego actualizado exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar mejor juego del usuario {UsuarioId}", usuarioId);
                return StatusCode(500, new ApiResponse<EstadisticasJugador>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene los mejores jugadores por tier
        /// </summary>
        /// <param name="tier">Tier a consultar</param>
        /// <returns>Lista de jugadores del tier</returns>
        [HttpGet("top/tier/{tier}")]
        public async Task<ActionResult<ApiResponse<object>>> GetTopPlayersByTier(string tier)
        {
            try
            {
                var jugadores = await _estadisticasJugadorService.GetTopPlayersByTierAsync(tier);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = jugadores,
                    Message = $"Top jugadores del tier {tier} obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener top jugadores del tier {Tier}", tier);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene los mejores jugadores por win rate
        /// </summary>
        /// <param name="limit">Límite de resultados (default: 10)</param>
        /// <returns>Lista de mejores jugadores por win rate</returns>
        [HttpGet("top/winrate")]
        public async Task<ActionResult<ApiResponse<object>>> GetTopPlayersByWinRate([FromQuery] int limit = 10)
        {
            try
            {
                var jugadores = await _estadisticasJugadorService.GetTopPlayersByWinRateAsync(limit);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = jugadores,
                    Message = $"Top {limit} jugadores por win rate obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener top jugadores por win rate");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene los mejores jugadores por puntos
        /// </summary>
        /// <param name="limit">Límite de resultados (default: 10)</param>
        /// <returns>Lista de mejores jugadores por puntos</returns>
        [HttpGet("top/points")]
        public async Task<ActionResult<ApiResponse<object>>> GetTopPlayersByPoints([FromQuery] int limit = 10)
        {
            try
            {
                var jugadores = await _estadisticasJugadorService.GetTopPlayersByPointsAsync(limit);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = jugadores,
                    Message = $"Top {limit} jugadores por puntos obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener top jugadores por puntos");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }

    /// <summary>
    /// Clase para el request de actualización de estadísticas
    /// </summary>
    public class UpdateStatsRequest
    {
        public int Kills { get; set; }
        public int Deaths { get; set; }
        public int Assists { get; set; }
        public bool Won { get; set; }
    }
}
