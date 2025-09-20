using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriasJuegosController : BaseApiController
    {
        private readonly ICategoriasJuegosService _categoriasJuegosService;

        public CategoriasJuegosController(ICategoriasJuegosService categoriasJuegosService)
        {
            _categoriasJuegosService = categoriasJuegosService;
        }
        
        /// <summary>
        /// Obtiene todas las categorías de juegos
        /// </summary>
        /// <returns>Categorías de juegos</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _categoriasJuegosService.GetAllAsync();
            return OkResponse(result);
        }

        /// <summary>
        /// Crea una nueva categoría de juego
        /// </summary>
        /// <param name="categoria">Datos de la categoría a crear</param>
        /// <returns>Categoría creada</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CategoriasJuegos categoria)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var categoriaCreada = await _categoriasJuegosService.CreateAsync(categoria);

                return OkResponse(categoriaCreada);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error creando la categoría: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza una categoría existente
        /// </summary>
        /// <param name="id">ID de la categoría a actualizar</param>
        /// <param name="categoria">Nuevos datos de la categoría</param>
        /// <returns>Categoría actualizada</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoriasJuegos categoria)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var categoriaActualizada = await _categoriasJuegosService.UpdateAsync(id, categoria);

                return OkResponse(categoriaActualizada);
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error actualizando la categoría: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina una categoría
        /// </summary>
        /// <param name="id">ID de la categoría a eliminar</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resultado = await _categoriasJuegosService.DeleteAsync(id);

                if (resultado)
                    return OkResponse(true);

                return NotFoundResponse($"No se encontró la categoría con ID: {id}");
                
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error eliminando la categoría: {ex.Message}");
            }
        }
    }
}
