using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IDynamicService
    {
        /// <summary>
        /// Ejecuta operaciones dinámicas sobre entidades
        /// </summary>
        /// <param name="request">Request con información de la operación</param>
        /// <returns>Datos paginados de las entidades</returns>
        Task<PagedResult<T>> ExecuteMethodDynamicAsync<T>(DynamicRequestDto request);
    }
} 
