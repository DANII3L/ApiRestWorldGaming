using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class JuegosController : BaseApiController
    {
        private readonly IJuegosService _juegosService;

        public JuegosController(IJuegosService juegosService)
        {
            _juegosService = juegosService;
        }

        /// <summary>
        /// Obtiene todos los juegos
        /// </summary>
        /// <returns>Juegos</returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _juegosService.GetAllAsync();
            return OkResponse(result);
        }

        /// <summary>
        /// Crea un nuevo juego
        /// </summary>
        /// <param name="juegoDto">Datos del juego a crear</param>
        /// <returns>Juego creado</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Juegos juego)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var juegoCreado = await _juegosService.CreateAsync(juego);

                return OkResponse(juegoCreado);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error creando el juego: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene un juego por su ID
        /// </summary>
        /// <param name="id">ID del juego</param>
        /// <returns>Juego</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var juego = await _juegosService.GetByIdAsync(id);
            return OkResponse(juego);
        }

        /// <summary>
        /// Actualiza un juego existente
        /// </summary>
        /// <param name="id">ID del juego a actualizar</param>
        /// <param name="juego">Nuevos datos del juego</param>
        /// <returns>Juego actualizado</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Juegos juego)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var juegoActualizado = await _juegosService.UpdateAsync(id, juego);

                return OkResponse(juegoActualizado);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error actualizando el juego: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina un juego
        /// </summary>
        /// <param name="id">ID del juego a eliminar</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resultado = await _juegosService.DeleteAsync(id);

                if (resultado)
                    return OkResponse(true);

                return NotFoundResponse($"No se encontró el juego con ID: {id}");
                
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error eliminando el juego: {ex.Message}");
            }
        }
    }
}
