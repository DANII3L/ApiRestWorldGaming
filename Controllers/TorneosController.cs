using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Validators;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TorneosController : BaseApiController
    {
        private readonly ITorneosService _torneosService;
        private readonly IValidatorService _validatorService;

        public TorneosController(ITorneosService torneosService, IValidatorService validatorService)
        {
            _torneosService = torneosService;
            _validatorService = validatorService;
        }

        /// <summary>
        /// Obtiene todos los torneos
        /// </summary>
        /// <returns>Torneos</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? IsActive, [FromQuery] string? Estado, [FromQuery] string? JuegoId, [FromQuery] string? Nombre, [FromQuery] int? CreadorId)
        {
            try
            {
                var result = await _torneosService.GetAllAsync(IsActive, Estado, JuegoId, Nombre, CreadorId);
                return OkResponse(result);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al obtener los torneos: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene un torneo por su ID
        /// </summary>
        /// <param name="id">ID del torneo</param>
        /// <returns>Torneo</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _torneosService.GetByIdAsync(id);
                return OkResponse(result);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al obtener el torneo: {ex.Message}");
            }
        }

        /// <summary>
        /// Crea un nuevo torneo
        /// </summary>
        /// <param name="torneo">Datos del torneo a crear</param>
        /// <returns>Torneo creado</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Torneos torneo)
        {
            try
            {
                var validationResult = _validatorService.ValidateForCreate(torneo);
                if (!_validatorService.IsValid(validationResult))
                {
                    var errors = _validatorService.GetErrors(validationResult);
                    return BadRequestResponse($"Datos de entrada inválidos: {string.Join(", ", errors)}");
                }

                var torneoCreado = await _torneosService.CreateAsync(torneo);

                return OkResponse(torneoCreado);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error creando el torneo: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza un torneo existente
        /// </summary>
        /// <param name="torneo">Nuevos datos del torneo</param>
        /// <returns>Torneo actualizado</returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Torneos torneo)
        {
            try
            {
                var validationResult = _validatorService.ValidateForUpdate(torneo);
                if (!_validatorService.IsValid(validationResult))
                {
                    var errors = _validatorService.GetErrors(validationResult);
                    return BadRequestResponse($"Datos de entrada inválidos: {string.Join(", ", errors)}");
                }

                var torneoActualizado = await _torneosService.UpdateAsync(torneo);

                return OkResponse(torneoActualizado);
            }
            catch (ArgumentException ex)
            {
                return NotFoundResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error actualizando el torneo: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina un torneo
        /// </summary>
        /// <param name="id">ID del torneo a eliminar</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequestResponse("El ID debe ser mayor a 0");

                var resultado = await _torneosService.DeleteAsync(id);

                if (resultado)
                    return OkResponse(true);

                return NotFoundResponse($"No se encontró el torneo con ID: {id}");
                
            }
            catch (ArgumentException ex)
            {
                return NotFoundResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error eliminando el torneo: {ex.Message}");
            }
        }
    }
}
