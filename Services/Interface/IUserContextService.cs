namespace ApiRestWorldGaming.Services.Interface
{
    /// <summary>
    /// Servicio para obtener información del usuario autenticado desde el contexto HTTP
    /// </summary>
    public interface IUserContextService
    {
        /// <summary>
        /// Obtiene el ID del usuario autenticado desde los claims JWT
        /// </summary>
        /// <returns>ID del usuario o null si no está autenticado</returns>
        int? GetCurrentUserId();

        /// <summary>
        /// Obtiene el email del usuario autenticado
        /// </summary>
        /// <returns>Email del usuario o null si no está autenticado</returns>
        string? GetCurrentUserEmail();

        /// <summary>
        /// Obtiene el rol del usuario autenticado
        /// </summary>
        /// <returns>Rol del usuario o null si no está autenticado</returns>
        string? GetCurrentUserRole();

        /// <summary>
        /// Verifica si el usuario actual está autenticado
        /// </summary>
        /// <returns>True si está autenticado, false en caso contrario</returns>
        bool IsAuthenticated();
    }
}

