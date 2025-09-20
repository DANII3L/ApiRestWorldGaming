using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaletasJuegoController : BaseApiController
    {
        private readonly IPaletasJuegoService _paletasJuegoService;

        public PaletasJuegoController(IPaletasJuegoService paletasJuegoService)
        {
            _paletasJuegoService = paletasJuegoService;
        }

        /// <summary>
        /// Obtiene todas las paletas de colores
        /// </summary>
        /// <returns>Paletas de colores</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _paletasJuegoService.GetAllAsync();
            return OkResponse(result);
        }

        /// <summary>
        /// Crea una nueva paleta de colores
        /// </summary>
        /// <param name="paleta">Datos de la paleta de colores a crear</param>
        /// <returns>Paleta de colores creada</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PaletasJuego paleta)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var paletaCreada = await _paletasJuegoService.CreateAsync(paleta);

                return OkResponse(paletaCreada);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error creando la paleta de colores: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza una paleta de colores existente
        /// </summary>
        /// <param name="id">ID de la paleta de colores a actualizar</param>
        /// <param name="paleta">Nuevos datos de la paleta de colores</param>
        /// <returns>Paleta de colores actualizada</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PaletasJuego paleta)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var paletaActualizada = await _paletasJuegoService.UpdateAsync(id, paleta);

                return OkResponse(paletaActualizada);
            }
            catch (ArgumentException ex)
            {
                return NotFoundResponse(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error actualizando la paleta de colores: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina una paleta de colores
        /// </summary>
        /// <param name="id">ID de la paleta de colores a eliminar</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resultado = await _paletasJuegoService.DeleteAsync(id);

                if (resultado)
                {
                    return OkResponse(true, "Paleta de colores eliminada exitosamente");
                }
                else
                {
                    return NotFoundResponse($"No se encontró la paleta de colores con ID: {id}");
                }
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error eliminando la paleta de colores: {ex.Message}");
            }
        }
    }
}
