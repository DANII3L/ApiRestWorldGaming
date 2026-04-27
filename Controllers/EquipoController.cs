using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EquipoController : BaseApiController
    {
        private readonly IEquipoService _equipoService;
        private readonly IStorageService _storageService;
        private readonly ILogger<EquipoController> _logger;

        public EquipoController(IEquipoService equipoService, IStorageService storageService, ILogger<EquipoController> logger)
        {
            _equipoService = equipoService;
            _storageService = storageService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene todos los equipos
        /// </summary>
        /// <returns>Lista de equipos</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllEquipos()
        {
            try
            {
                var equipos = await _equipoService.GetAllAsync();
                return OkResponse(equipos, "Equipos obtenidos exitosamente");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en obtener equipos: {Message}", ex.Message);
                return BadRequestResponse($"Error al obtener los equipos: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene un equipo por ID
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <returns>Equipo encontrado</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEquipoById(int id)
        {
            try
            {
                var equipo = await _equipoService.GetByIdAsync(id);
                if (equipo == null)
                {
                    return NotFoundResponse("Equipo no encontrado");
                }

                return OkResponse(equipo, "Equipo obtenido exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al obtener el equipo: {ex.Message}");
            }
        }

        /// <summary>
        /// Crea un equipo con logo e imagen
        /// </summary>
        /// <param name="request">Datos del equipo y archivos</param>
        /// <returns>Equipo creado</returns>
        [HttpPost]
        [Route("CrearEquipo")]
        public async Task<IActionResult> CrearEquipo([FromForm] EquipoCreateFormDto request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var equipo = new Equipo
                {
                    Nombre = request.Nombre,
                    Descripcion = request.Descripcion,
                    Tag = request.Tag,
                    CreadorId = request.CreadorId,
                    IsActive = request.IsActive
                };

                // Si se proporcionó un logo, subirlo
                if (request.Logo != null)
                {
                    var logoUrl = await _storageService.UploadImageAsync(request.Logo, "equipos-logos");
                    equipo.Logo = logoUrl;
                }

                // Si se proporcionó una imagen, subirla
                if (request.Imagen != null)
                {
                    var imageUrl = await _storageService.UploadImageAsync(request.Imagen, "equipos-imagenes");
                    equipo.Imagen = imageUrl;
                }

                // Crear el equipo usando el servicio
                var nuevoEquipo = await _equipoService.CreateAsync(equipo);

                return OkResponse(nuevoEquipo, "Equipo creado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al crear el equipo: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <param name="equipo">Datos actualizados del equipo</param>
        /// <returns>Equipo actualizado</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarEquipo(int id, [FromBody] Equipo equipo)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequestResponse("Datos de entrada inválidos");

                var equipoActualizado = await _equipoService.UpdateAsync(id, equipo);
                return OkResponse(equipoActualizado, "Equipo actualizado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al actualizar el equipo: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarEquipo(int id)
        {
            try
            {
                var resultado = await _equipoService.DeleteAsync(id);
                return OkResponse(resultado, "Equipo eliminado exitosamente");
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al eliminar el equipo: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza el logo de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <param name="logo">Nuevo logo</param>
        /// <returns>URL del nuevo logo</returns>
        [HttpPut("{id}/logo")]
        public async Task<IActionResult> ActualizarLogoEquipo(int id, IFormFile logo)
        {
            try
            {
                if (logo == null)
                {
                    return BadRequestResponse("No se proporcionó ningún logo");
                }

                // Verificar que el equipo existe
                var equipoExistente = await _equipoService.GetByIdAsync(id);
                if (equipoExistente == null)
                {
                    return NotFoundResponse("Equipo no encontrado");
                }

                // Eliminar logo anterior si existe
                if (!string.IsNullOrEmpty(equipoExistente.Logo))
                {
                    await _storageService.DeleteImageAsync(equipoExistente.Logo, "equipos-logos");
                }

                // Subir nuevo logo
                var nuevoLogoUrl = await _storageService.UploadImageAsync(logo, "equipos-logos");

                // Actualizar en la BD
                var equipo = new Equipo
                {
                    Id = id,
                    Nombre = equipoExistente.Nombre,
                    Descripcion = equipoExistente.Descripcion,
                    Logo = nuevoLogoUrl,
                    Imagen = equipoExistente.Imagen,
                    Tag = equipoExistente.Tag,
                    CreadorId = equipoExistente.CreadorId,
                    IsActive = equipoExistente.IsActive
                };

                await _equipoService.UpdateAsync(id, equipo);

                _logger.LogInformation("Logo actualizado para equipo {EquipoId}: {LogoUrl}", id, nuevoLogoUrl);

                return OkResponse(nuevoLogoUrl, "Logo actualizado exitosamente");
            }
            catch (ArgumentException ex)
            {
                return BadRequestResponse($"Error al actualizar el logo: {ex.Message}");
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al actualizar el logo: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza la imagen de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <param name="imagen">Nueva imagen</param>
        /// <returns>URL de la nueva imagen</returns>
        [HttpPut("{id}/imagen")]
        public async Task<IActionResult> ActualizarImagenEquipo(int id, IFormFile imagen)
        {
            try
            {
                if (imagen == null)
                {
                    return BadRequestResponse("No se proporcionó ninguna imagen");
                }

                // Verificar que el equipo existe
                var equipoExistente = await _equipoService.GetByIdAsync(id);
                if (equipoExistente == null)
                {
                    return NotFoundResponse("Equipo no encontrado");
                }

                // Eliminar imagen anterior si existe
                if (!string.IsNullOrEmpty(equipoExistente.Imagen))
                {
                    await _storageService.DeleteImageAsync(equipoExistente.Imagen, "equipos-imagenes");
                }

                // Subir nueva imagen
                var nuevaImageUrl = await _storageService.UploadImageAsync(imagen, "equipos-imagenes");

                // Actualizar en la BD
                var equipo = new Equipo
                {
                    Id = id,
                    Nombre = equipoExistente.Nombre,
                    Descripcion = equipoExistente.Descripcion,
                    Logo = equipoExistente.Logo,
                    Imagen = nuevaImageUrl,
                    Tag = equipoExistente.Tag,
                    CreadorId = equipoExistente.CreadorId,
                    IsActive = equipoExistente.IsActive
                };

                await _equipoService.UpdateAsync(id, equipo);

                _logger.LogInformation("Imagen actualizada para equipo {EquipoId}: {ImageUrl}", id, nuevaImageUrl);

                return OkResponse(nuevaImageUrl, "Imagen actualizada exitosamente");
            }
            catch (ArgumentException ex)
            {
                return BadRequestResponse($"Error al actualizar la imagen: {ex.Message}");
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al actualizar la imagen: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina el logo de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}/logo")]
        public async Task<IActionResult> EliminarLogoEquipo(int id)
        {
            try
            {
                // Obtener el equipo de la BD
                var equipo = await _equipoService.GetByIdAsync(id);
                if (equipo == null)
                {
                    return NotFoundResponse("Equipo no encontrado");
                }

                if (string.IsNullOrEmpty(equipo.Logo))
                    return BadRequestResponse("El equipo no tiene logo");

                // Eliminar logo del almacenamiento
                var result = await _storageService.DeleteImageAsync(equipo.Logo, "equipos-logos");

                if (result)
                {
                    // Actualizar en la BD
                    var equipoActualizado = new Equipo
                    {
                        Id = id,
                        Nombre = equipo.Nombre,
                        Descripcion = equipo.Descripcion,
                        Logo = null,
                        Imagen = equipo.Imagen,
                        Tag = equipo.Tag,
                        CreadorId = equipo.CreadorId,
                        IsActive = equipo.IsActive
                    };

                    await _equipoService.UpdateAsync(id, equipoActualizado);

                    _logger.LogInformation("Logo eliminado del equipo {EquipoId}", id);
                    return OkResponse("Logo eliminado exitosamente");
                }
                else
                {
                    return NotFoundResponse("No se pudo eliminar el logo");
                }
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al eliminar el logo: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina la imagen de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}/imagen")]
        public async Task<IActionResult> EliminarImagenEquipo(int id)
        {
            try
            {
                // Obtener el equipo de la BD
                var equipo = await _equipoService.GetByIdAsync(id);
                if (equipo == null)
                {
                    return NotFoundResponse("Equipo no encontrado");
                }

                if (string.IsNullOrEmpty(equipo.Imagen))
                {
                    return BadRequestResponse("El equipo no tiene imagen");
                }

                // Eliminar imagen del almacenamiento
                var result = await _storageService.DeleteImageAsync(equipo.Imagen, "equipos-imagenes");

                if (result)
                {
                    // Actualizar en la BD
                    var equipoActualizado = new Equipo
                    {
                        Id = id,
                        Nombre = equipo.Nombre,
                        Descripcion = equipo.Descripcion,
                        Logo = equipo.Logo,
                        Imagen = null,
                        Tag = equipo.Tag,
                        CreadorId = equipo.CreadorId,
                        IsActive = equipo.IsActive
                    };

                    await _equipoService.UpdateAsync(id, equipoActualizado);

                    _logger.LogInformation("Imagen eliminada del equipo {EquipoId}", id);
                    return OkResponse("Imagen eliminada exitosamente");
                }
                else
                {
                    return NotFoundResponse("No se pudo eliminar la imagen");
                }
            }
            catch (Exception ex)
            {
                return BadRequestResponse($"Error al eliminar la imagen: {ex.Message}");
            }
        }
    }
}