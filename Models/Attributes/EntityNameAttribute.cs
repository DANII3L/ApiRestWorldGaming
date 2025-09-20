using System;

namespace ApiRestWorldGaming.Models.Attributes
{
    /// <summary>
    /// Atributo que especifica el nombre de la entidad para el mapeo dinámico
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class EntityNameAttribute : Attribute
    {
        /// <summary>
        /// Nombre de la entidad para el mapeo dinámico
        /// </summary>
        public string EntityName { get; }

        /// <summary>
        /// Inicializa una nueva instancia del atributo EntityName
        /// </summary>
        /// <param name="entityName">Nombre de la entidad</param>
        public EntityNameAttribute(string entityName)
        {
            EntityName = entityName ?? throw new ArgumentNullException(nameof(entityName));
        }
    }
}
