namespace ApiRestWorldGaming.Services.Interface
{
    /// <summary>
    /// Interfaz para configurar servicios dinámicos de forma extensible
    /// </summary>
    public interface IDynamicServiceConfiguration
    {
        /// <summary>
        /// Obtiene los tipos de entidades válidas
        /// </summary>
        Dictionary<string, Type> GetValidEntityTypes();

        /// <summary>
        /// Registra un nuevo tipo de entidad
        /// </summary>
        void RegisterEntityType(string entityType, Type entityClass);

        /// <summary>
        /// Valida si un tipo de entidad es válido
        /// </summary>
        bool IsValidEntityType(string entityType);

        /// <summary>
        /// Obtiene el tipo de clase para una entidad
        /// </summary>
        Type? GetEntityType(string entityType);
    }
} 
