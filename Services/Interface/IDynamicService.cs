using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;

namespace ApiRestWorldGaming.Services.Interface
{
    public interface IDynamicService
    {

        /// <summary>
        /// Método optimizado que usa helpers internos para mejor rendimiento
        /// </summary>
        /// <param name="entityType">Tipo de entidad</param>
        /// <param name="parameters">Parámetros de filtro</param>
        /// <returns>Datos de las entidades encontradas</returns>
        Task<PagedResult<T>> ExecuteMethodDynamicAsync<T>(string entityType, string operation, object? model = null);

        /// <summary>
        /// Obtiene información del servicio y estadísticas
        /// </summary>
        /// <returns>Diccionario con información del servicio</returns>
        Dictionary<string, object> GetServiceInfo();

        /// <summary>
        /// Limpia el cache de métodos genéricos
        /// </summary>
        void ClearCache();
        
        /// <summary>
        /// Obtiene información extendida del servicio incluyendo estadísticas de cache
        /// </summary>
        /// <returns>Diccionario con información extendida del servicio</returns>
        Dictionary<string, object> GetExtendedServiceInfo();
    }
} 
