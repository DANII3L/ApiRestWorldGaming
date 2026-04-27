using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Validators;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JugadorEquipoController : BaseApiController
    {
        private readonly IJugadorEquipoService _jugadorEquipoService;
        private readonly ILogger<JugadorEquipoController> _logger;

        public JugadorEquipoController(IJugadorEquipoService jugadorEquipoService, ILogger<JugadorEquipoController> logger)
        {
            _jugadorEquipoService = jugadorEquipoService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todas las relaciones jugador-equipo
        /// </summary>
        /// <returns>Lista de relaciones jugador-equipo</returns>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<object>>> GetAllJugadorEquipos()
        {
            try
            {
                var jugadorEquipos = await _jugadorEquipoService.GetAllAsync();
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = jugadorEquipos,
                    Message = "Relaciones jugador-equipo obtenidas exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener relaciones jugador-equipo");
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene una relación jugador-equipo por ID
        /// </summary>
        /// <param name="id">ID de la relación</param>
        /// <returns>Relación encontrada</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<JugadorEquipoDto>>> GetJugadorEquipoById(int id)
        {
            try
            {
                var jugadorEquipo = await _jugadorEquipoService.GetByIdAsync(id);
                if (jugadorEquipo == null)
                {
                    return NotFound(new ApiResponse<JugadorEquipoDto>
                    {
                        Success = false,
                        Message = "Relación jugador-equipo no encontrada"
                    });
                }

                return Ok(new ApiResponse<JugadorEquipoDto>
                {
                    Success = true,
                    Data = jugadorEquipo,
                    Message = "Relación jugador-equipo obtenida exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener relación jugador-equipo {Id}", id);
                return StatusCode(500, new ApiResponse<JugadorEquipoDto>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene todos los jugadores de un equipo
        /// </summary>
        /// <param name="equipoId">ID del equipo</param>
        /// <returns>Lista de jugadores del equipo</returns>
        [HttpGet("equipo/{equipoId}")]
        public async Task<ActionResult<ApiResponse<object>>> GetJugadoresByEquipo(int equipoId)
        {
            try
            {
                var jugadores = await _jugadorEquipoService.GetByEquipoIdAsync(equipoId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = jugadores,
                    Message = "Jugadores del equipo obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener jugadores del equipo {EquipoId}", equipoId);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Obtiene todos los equipos de un jugador
        /// </summary>
        /// <param name="usuarioId">ID del usuario/jugador</param>
        /// <returns>Lista de equipos del jugador</returns>
        [HttpGet("jugador/{usuarioId}")]
        public async Task<ActionResult<ApiResponse<object>>> GetEquiposByJugador(int usuarioId)
        {
            try
            {
                var equipos = await _jugadorEquipoService.GetByUsuarioIdAsync(usuarioId);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Data = equipos,
                    Message = "Equipos del jugador obtenidos exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener equipos del jugador {UsuarioId}", usuarioId);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Agrega un jugador a un equipo
        /// </summary>
        /// <param name="jugadorEquipo">Datos de la relación jugador-equipo</param>
        /// <returns>Relación creada</returns>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<JugadorEquipo>>> AgregarJugadorAEquipo([FromBody] JugadorEquipo jugadorEquipo)
        {
            try
            {
                // Validar para creación
                var validationResult = StaticJugadorEquipoValidator.ValidateForCreate(jugadorEquipo);
                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<JugadorEquipo>
                    {
                        Success = false,
                        Message = "Datos de entrada inválidos"
                    });
                }

                var nuevaRelacion = await _jugadorEquipoService.CreateAsync(jugadorEquipo);

                return Ok(new ApiResponse<JugadorEquipo>
                {
                    Success = true,
                    Data = nuevaRelacion,
                    Message = "Jugador agregado al equipo exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al agregar jugador al equipo");
                return StatusCode(500, new ApiResponse<JugadorEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza una relación jugador-equipo
        /// </summary>
        /// <param name="id">ID de la relación</param>
        /// <param name="jugadorEquipo">Datos actualizados</param>
        /// <returns>Relación actualizada</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<JugadorEquipo>>> ActualizarJugadorEquipo(int id, [FromBody] JugadorEquipo jugadorEquipo)
        {
            try
            {
                // Validar para actualización
                var validationResult = StaticJugadorEquipoValidator.ValidateForUpdate(jugadorEquipo);
                if (!validationResult.IsValid)
                {
                    return BadRequest(new ApiResponse<JugadorEquipo>
                    {
                        Success = false,
                        Message = "Datos de entrada inválidos"
                    });
                }

                var relacionActualizada = await _jugadorEquipoService.UpdateAsync(id, jugadorEquipo);
                return Ok(new ApiResponse<JugadorEquipo>
                {
                    Success = true,
                    Data = relacionActualizada,
                    Message = "Relación jugador-equipo actualizada exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<JugadorEquipo>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar relación jugador-equipo {Id}", id);
                return StatusCode(500, new ApiResponse<JugadorEquipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Elimina una relación jugador-equipo
        /// </summary>
        /// <param name="id">ID de la relación</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> EliminarJugadorEquipo(int id)
        {
            try
            {
                var resultado = await _jugadorEquipoService.DeleteAsync(id);
                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Data = resultado,
                    Message = "Relación jugador-equipo eliminada exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar relación jugador-equipo {Id}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Remueve un jugador de un equipo específico
        /// </summary>
        /// <param name="usuarioId">ID del usuario/jugador</param>
        /// <param name="equipoId">ID del equipo</param>
        /// <returns>Resultado de la remoción</returns>
        [HttpDelete("jugador/{usuarioId}/equipo/{equipoId}")]
        public async Task<ActionResult<ApiResponse<bool>>> RemoverJugadorDeEquipo(int usuarioId, int equipoId)
        {
            try
            {
                var resultado = await _jugadorEquipoService.RemoveJugadorFromEquipoAsync(usuarioId, equipoId);
                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Data = resultado,
                    Message = "Jugador removido del equipo exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al remover jugador {UsuarioId} del equipo {EquipoId}", usuarioId, equipoId);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Establece o remueve el capitán de un equipo
        /// </summary>
        /// <param name="id">ID de la relación jugador-equipo</param>
        /// <param name="esCapitan">True para establecer como capitán, false para remover</param>
        /// <returns>Resultado de la operación</returns>
        [HttpPut("{id}/capitan")]
        public async Task<ActionResult<ApiResponse<bool>>> SetCapitan(int id, [FromBody] bool esCapitan)
        {
            try
            {
                var resultado = await _jugadorEquipoService.SetCapitanAsync(id, esCapitan);
                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Data = resultado,
                    Message = esCapitan ? "Capitán establecido exitosamente" : "Capitán removido exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al establecer capitán para relación {Id}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Establece o remueve el estado de titular de un jugador
        /// </summary>
        /// <param name="id">ID de la relación jugador-equipo</param>
        /// <param name="esTitular">True para establecer como titular, false para remover</param>
        /// <returns>Resultado de la operación</returns>
        [HttpPut("{id}/titular")]
        public async Task<ActionResult<ApiResponse<bool>>> SetTitular(int id, [FromBody] bool esTitular)
        {
            try
            {
                var resultado = await _jugadorEquipoService.SetTitularAsync(id, esTitular);
                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Data = resultado,
                    Message = esTitular ? "Jugador establecido como titular exitosamente" : "Jugador removido de titulares exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return NotFound(new ApiResponse<bool>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al establecer titular para relación {Id}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }
}

