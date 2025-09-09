using Microsoft.AspNetCore.Mvc;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : BaseApiController
    {
        private readonly IStorageService _storageService;
        private readonly ILogger<ImageController> _logger;

        public ImageController(IStorageService storageService, ILogger<ImageController> logger)
        {
            _storageService = storageService;
            _logger = logger;
        }

        /// <summary>
        /// Sube una imagen al almacenamiento
        /// </summary>
        /// <param name="file">Archivo de imagen</param>
        /// <param name="container">Nombre del contenedor (opcional)</param>
        /// <returns>URL de la imagen subida</returns>
        [HttpPost("upload")]
        public async Task<ActionResult<ApiResponse<string>>> UploadImage(IFormFile file, string? container = null)
        {
            try
            {
                if (file == null)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "No se proporcionó ningún archivo"
                    });
                }

                var imageUrl = await _storageService.UploadImageAsync(file, container ?? "images");

                _logger.LogInformation("Imagen subida exitosamente: {ImageUrl}", imageUrl);

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Data = imageUrl,
                    Message = "Imagen subida exitosamente"
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Error de validación al subir imagen: {Message}", ex.Message);
                return BadRequest(new ApiResponse<string>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al subir imagen");
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error interno del servidor al subir la imagen"
                });
            }
        }

        /// <summary>
        /// Sube múltiples imágenes al almacenamiento
        /// </summary>
        /// <param name="files">Lista de archivos de imagen</param>
        /// <param name="container">Nombre del contenedor (opcional)</param>
        /// <returns>Lista de URLs de las imágenes subidas</returns>
        [HttpPost("upload-multiple")]
        public async Task<ActionResult<ApiResponse<List<string>>>> UploadMultipleImages(IFormFileCollection files, string? container = null)
        {
            try
            {
                if (files == null || files.Count == 0)
                {
                    return BadRequest(new ApiResponse<List<string>>
                    {
                        Success = false,
                        Message = "No se proporcionaron archivos"
                    });
                }

                if (files.Count > 10)
                {
                    return BadRequest(new ApiResponse<List<string>>
                    {
                        Success = false,
                        Message = "Máximo 10 imágenes por lote"
                    });
                }

                var imageUrls = new List<string>();
                var errors = new List<string>();

                foreach (var file in files)
                {
                    try
                    {
                        var imageUrl = await _storageService.UploadImageAsync(file, container ?? "images");
                        imageUrls.Add(imageUrl);
                    }
                    catch (ArgumentException ex)
                    {
                        errors.Add($"Error con {file.FileName}: {ex.Message}");
                    }
                }

                if (errors.Any())
                {
                    return BadRequest(new ApiResponse<List<string>>
                    {
                        Success = false,
                        Data = imageUrls,
                        Message = $"Algunas imágenes no se pudieron subir: {string.Join(", ", errors)}"
                    });
                }

                _logger.LogInformation("Se subieron {Count} imágenes exitosamente", imageUrls.Count);

                return Ok(new ApiResponse<List<string>>
                {
                    Success = true,
                    Data = imageUrls,
                    Message = $"Se subieron {imageUrls.Count} imágenes exitosamente"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al subir múltiples imágenes");
                return StatusCode(500, new ApiResponse<List<string>>
                {
                    Success = false,
                    Message = "Error interno del servidor al subir las imágenes"
                });
            }
        }

        /// <summary>
        /// Elimina una imagen del almacenamiento
        /// </summary>
        /// <param name="imageUrl">URL de la imagen a eliminar</param>
        /// <param name="container">Nombre del contenedor (opcional)</param>
        /// <returns>Resultado de la eliminación</returns>
        [HttpDelete("delete")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteImage(string imageUrl, string? container = null)
        {
            try
            {
                if (string.IsNullOrEmpty(imageUrl))
                {
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "URL de imagen es requerida"
                    });
                }

                var result = await _storageService.DeleteImageAsync(imageUrl, container ?? "images");

                if (result)
                {
                    _logger.LogInformation("Imagen eliminada exitosamente: {ImageUrl}", imageUrl);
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
                        Message = "Imagen no encontrada"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar imagen: {ImageUrl}", imageUrl);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor al eliminar la imagen"
                });
            }
        }

        /// <summary>
        /// Verifica si una imagen existe en el almacenamiento
        /// </summary>
        /// <param name="imageName">Nombre de la imagen</param>
        /// <param name="container">Nombre del contenedor (opcional)</param>
        /// <returns>True si la imagen existe</returns>
        [HttpGet("exists")]
        public async Task<ActionResult<ApiResponse<bool>>> ImageExists(string imageName, string? container = null)
        {
            try
            {
                if (string.IsNullOrEmpty(imageName))
                {
                    return BadRequest(new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Nombre de imagen es requerido"
                    });
                }

                var exists = await _storageService.ImageExistsAsync(imageName, container ?? "images");

                return Ok(new ApiResponse<bool>
                {
                    Success = true,
                    Data = exists,
                    Message = exists ? "La imagen existe" : "La imagen no existe"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar existencia de imagen: {ImageName}", imageName);
                return StatusCode(500, new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }
}
