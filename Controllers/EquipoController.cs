using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipoController : BaseApiController
    {
        private readonly IStorageService _storageService;
        private readonly ILogger<EquipoController> _logger;

        public EquipoController(IStorageService storageService, ILogger<EquipoController> logger)
        {
            _storageService = storageService;
            _logger = logger;
        }

        /// <summary>
        /// Crea un equipo con logo e imagen
        /// </summary>
        /// <param name="equipo">Datos del equipo</param>
        /// <param name="logo">Logo del equipo (opcional)</param>
        /// <param name="imagen">Imagen del equipo (opcional)</param>
        /// <returns>Equipo creado</returns>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<Equipo>>> CrearEquipo(
            [FromForm] Equipo equipo, 
            IFormFile? logo = null, 
            IFormFile? imagen = null)
        {
            try
            {
                // Aquí normalmente guardarías en la base de datos
                var nuevoEquipo = new Equipo
                {
                    Id = 1, // Esto vendría de la BD
                    Nombre = equipo.Nombre,
                    Descripcion = equipo.Descripcion,
                    Tag = equipo.Tag,
                    CreadorId = equipo.CreadorId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Si se proporcionó un logo, subirlo
                if (logo != null)
                {
                    try
                    {
                        var logoUrl = await _storageService.UploadImageAsync(logo, "equipos-logos");
                        nuevoEquipo.Logo = logoUrl;
                        
                        _logger.LogInformation("Logo subido para equipo {EquipoId}: {LogoUrl}", nuevoEquipo.Id, logoUrl);
                    }
                    catch (ArgumentException ex)
                    {
                        return BadRequest(new ApiResponse<Equipo>
                        {
                            Success = false,
                            Message = $"Error con el logo: {ex.Message}"
                        });
                    }
                }

                // Si se proporcionó una imagen, subirla
                if (imagen != null)
                {
                    try
                    {
                        var imageUrl = await _storageService.UploadImageAsync(imagen, "equipos-imagenes");
                        nuevoEquipo.Imagen = imageUrl;
                        
                        _logger.LogInformation("Imagen subida para equipo {EquipoId}: {ImageUrl}", nuevoEquipo.Id, imageUrl);
                    }
                    catch (ArgumentException ex)
                    {
                        return BadRequest(new ApiResponse<Equipo>
                        {
                            Success = false,
                            Message = $"Error con la imagen: {ex.Message}"
                        });
                    }
                }

                // Convertir a DTO
                var equipoDto = new Equipo
                {
                    Id = nuevoEquipo.Id,
                    Nombre = nuevoEquipo.Nombre,
                    Descripcion = nuevoEquipo.Descripcion,
                    Logo = nuevoEquipo.Logo,
                    Imagen = nuevoEquipo.Imagen,
                    Tag = nuevoEquipo.Tag,
                    CreadorId = nuevoEquipo.CreadorId,
                    IsActive = nuevoEquipo.IsActive,
                    CreatedAt = nuevoEquipo.CreatedAt,
                    UpdatedAt = nuevoEquipo.UpdatedAt
                };

                return Ok(new ApiResponse<Equipo>
                {
                    Success = true,
                    Data = equipoDto,
                    Message = "Equipo creado exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear equipo");
                return StatusCode(500, new ApiResponse<Equipo>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza el logo de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <param name="logo">Nuevo logo</param>
        /// <returns>URL del nuevo logo</returns>
        [HttpPut("{id}/logo")]
        public async Task<ActionResult<ApiResponse<string>>> ActualizarLogoEquipo(int id, IFormFile logo)
        {
            try
            {
                if (logo == null)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "No se proporcionó ningún logo"
                    });
                }

                // Aquí normalmente verificarías que el equipo existe en la BD
                // var equipo = await _equipoService.GetByIdAsync(id);
                // if (equipo == null) return NotFound();

                // Eliminar logo anterior si existe
                // if (!string.IsNullOrEmpty(equipo.Logo))
                // {
                //     await _storageService.DeleteImageAsync(equipo.Logo, "equipos/logos");
                // }

                // Subir nuevo logo
                var nuevoLogoUrl = await _storageService.UploadImageAsync(logo, "equipos-logos");

                // Actualizar en la BD
                // equipo.Logo = nuevoLogoUrl;
                // equipo.UpdatedAt = DateTime.UtcNow;
                // await _equipoService.UpdateAsync(equipo);

                _logger.LogInformation("Logo actualizado para equipo {EquipoId}: {LogoUrl}", id, nuevoLogoUrl);

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Data = nuevoLogoUrl,
                    Message = "Logo actualizado exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar logo del equipo {EquipoId}", id);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Actualiza la imagen de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <param name="imagen">Nueva imagen</param>
        /// <returns>URL de la nueva imagen</returns>
        [HttpPut("{id}/imagen")]
        public async Task<ActionResult<ApiResponse<string>>> ActualizarImagenEquipo(int id, IFormFile imagen)
        {
            try
            {
                if (imagen == null)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "No se proporcionó ninguna imagen"
                    });
                }

                // Aquí normalmente verificarías que el equipo existe en la BD
                // var equipo = await _equipoService.GetByIdAsync(id);
                // if (equipo == null) return NotFound();

                // Eliminar imagen anterior si existe
                // if (!string.IsNullOrEmpty(equipo.Imagen))
                // {
                //     await _storageService.DeleteImageAsync(equipo.Imagen, "equipos/imagenes");
                // }

                // Subir nueva imagen
                var nuevaImageUrl = await _storageService.UploadImageAsync(imagen, "equipos-imagenes");

                // Actualizar en la BD
                // equipo.Imagen = nuevaImageUrl;
                // equipo.UpdatedAt = DateTime.UtcNow;
                // await _equipoService.UpdateAsync(equipo);

                _logger.LogInformation("Imagen actualizada para equipo {EquipoId}: {ImageUrl}", id, nuevaImageUrl);

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Data = nuevaImageUrl,
                    Message = "Imagen actualizada exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar imagen del equipo {EquipoId}", id);
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Elimina el logo de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}/logo")]
        public async Task<ActionResult<ApiResponse<bool>>> EliminarLogoEquipo(int id)
        {
            try
            {
                // Aquí normalmente obtendrías el equipo de la BD
                // var equipo = await _equipoService.GetByIdAsync(id);
                // if (equipo == null) return NotFound();

                // if (string.IsNullOrEmpty(equipo.Logo))
                // {
                //     return BadRequest(new ApiResponse<bool>
                //     {
                //         Success = false,
                //         Message = "El equipo no tiene logo"
                //     });
                // }

                // Eliminar logo del almacenamiento
                // var result = await _storageService.DeleteImageAsync(equipo.Logo, "equipos/logos");

                // if (result)
                // {
                //     // Actualizar en la BD
                //     equipo.Logo = null;
                //     equipo.UpdatedAt = DateTime.UtcNow;
                //     await _equipoService.UpdateAsync(equipo);
                // }

                // Simulación para el ejemplo
                var result = true;

                if (result)
                {
                    _logger.LogInformation("Logo eliminado del equipo {EquipoId}", id);
                    return Ok(new ApiResponse<bool>
                    {
                        Success = true,
                        Data = true,
                        Message = "Logo eliminado exitosamente"
                    });
                }
                else
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "No se pudo eliminar el logo"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar logo del equipo {EquipoId}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

        /// <summary>
        /// Elimina la imagen de un equipo
        /// </summary>
        /// <param name="id">ID del equipo</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("{id}/imagen")]
        public async Task<ActionResult<ApiResponse<bool>>> EliminarImagenEquipo(int id)
        {
            try
            {
                // Aquí normalmente obtendrías el equipo de la BD
                // var equipo = await _equipoService.GetByIdAsync(id);
                // if (equipo == null) return NotFound();

                // if (string.IsNullOrEmpty(equipo.Imagen))
                // {
                //     return BadRequest(new ApiResponse<bool>
                //     {
                //         Success = false,
                //         Message = "El equipo no tiene imagen"
                //     });
                // }

                // Eliminar imagen del almacenamiento
                // var result = await _storageService.DeleteImageAsync(equipo.Imagen, "equipos/imagenes");

                // if (result)
                // {
                //     // Actualizar en la BD
                //     equipo.Imagen = null;
                //     equipo.UpdatedAt = DateTime.UtcNow;
                //     await _equipoService.UpdateAsync(equipo);
                // }

                // Simulación para el ejemplo
                var result = true;

                if (result)
                {
                    _logger.LogInformation("Imagen eliminada del equipo {EquipoId}", id);
                    return Ok(new ApiResponse<bool>
                    {
                        Success = true,
                        Data = true,
                        Message = "Imagen eliminada exitosamente"
                    });
                }
                else
                {
                    return NotFound(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "No se pudo eliminar la imagen"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar imagen del equipo {EquipoId}", id);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }
}