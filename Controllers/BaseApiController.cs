using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiRestWorldGaming.Controllers
{
    /// <summary>
    /// Controlador base que proporciona métodos auxiliares para respuestas estandarizadas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BaseApiController : ControllerBase
    {
        /// <summary>
        /// Retorna una respuesta exitosa con datos
        /// </summary>
        protected IActionResult OkResponse<T>(T data, string message = "Operación exitosa")
        {
            return Ok(new ApiResponse<T> { Success = true, Data = data, Message = message });
        }

        /// <summary>
        /// Retorna una respuesta exitosa sin datos
        /// </summary>
        protected IActionResult OkResponse(string message)
        {
            return Ok(new ApiResponse<object> { Success = true, Message = message });
        }

        /// <summary>
        /// Retorna una respuesta de recurso no encontrado
        /// </summary>
        protected IActionResult NotFoundResponse(string message = "Recurso no encontrado")
        {
            return NotFound(new ApiResponse<object> { Success = false, Message = message });
        }

        /// <summary>
        /// Retorna una respuesta de petición inválida
        /// </summary>
        protected IActionResult BadRequestResponse(string message)
        {
            return BadRequest(new ApiResponse<object> { Success = false, Message = message });
        }

        /// <summary>
        /// Retorna una respuesta de no autorizado
        /// </summary>
        protected IActionResult UnauthorizedResponse(string message = "No autorizado")
        {
            return Unauthorized(new ApiResponse<object> { Success = false, Message = message });
        }

        /// <summary>
        /// Retorna una respuesta de error interno del servidor
        /// </summary>
        protected IActionResult InternalServerErrorResponse(string message = "Error interno del servidor")
        {
            return StatusCode(500, new ApiResponse<object> { Success = false, Message = message });
        }

        /// <summary>
        /// Maneja excepciones y retorna la respuesta apropiada según el tipo de excepción
        /// </summary>
        protected IActionResult HandleException(Exception ex, ILogger logger, string? operationName = null)
        {
            logger.LogError(ex, "Error en {Operation}: {Message}", operationName ?? "operación", ex.Message);

            return ex switch
            {
                KeyNotFoundException => NotFoundResponse(ex.Message),
                ArgumentException or ArgumentNullException => BadRequestResponse(ex.Message),
                InvalidOperationException => BadRequestResponse(ex.Message),
                UnauthorizedAccessException => UnauthorizedResponse(ex.Message),
                NotImplementedException => StatusCode(501, new ApiResponse<object> { Success = false, Message = "Funcionalidad no implementada" }),
                _ => InternalServerErrorResponse()
            };
        }
    }
} 
