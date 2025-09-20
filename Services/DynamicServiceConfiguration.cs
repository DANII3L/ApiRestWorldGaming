using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Models.Attributes;
using System.Reflection;

namespace ApiRestWorldGaming.Services
{
    /// <summary>
    /// Configuración de servicios dinámicos con tipos de entidades auto-detectados
    /// </summary>
    public class DynamicServiceConfiguration : IDynamicServiceConfiguration
    {
        private Dictionary<string, Type> _validEntityTypes;

        public DynamicServiceConfiguration()
        {
            _validEntityTypes = new Dictionary<string, Type>();
            AutoDiscoverEntityTypes();
        }

        /// <summary>
        /// Descubre automáticamente todos los tipos de entidades en el namespace Models
        /// </summary>
        private void AutoDiscoverEntityTypes()
        {
            try
            {
                // Obtener el assembly actual
                var assembly = Assembly.GetExecutingAssembly();
                
                // Obtener todos los tipos del namespace ApiRestWorldGaming.Models y ApiRestWorldGaming.Models.Dtos
                var modelTypes = assembly.GetTypes()
                    .Where(t => (t.Namespace == "ApiRestWorldGaming.Models" || 
                                t.Namespace == "ApiRestWorldGaming.Models.Dtos") &&
                               !t.Namespace!.Contains("Enums") &&
                               !t.Namespace!.Contains("Dynamic") &&
                               t.IsClass && 
                               !t.IsAbstract &&
                               !t.Name.EndsWith("Parameters") &&
                               !t.Name.EndsWith("Paginacion") &&
                               !t.Name.EndsWith("Result"))
                    .ToList();

                foreach (var type in modelTypes)
                {
                    var entityKey = GetEntityKey(type);
                    _validEntityTypes[entityKey] = type;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al auto-detectar tipos de entidades: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene la clave de entidad para un tipo, priorizando el atributo EntityName si existe
        /// </summary>
        private string GetEntityKey(Type type)
        {
            // Buscar el atributo EntityName
            var entityNameAttribute = type.GetCustomAttribute<EntityNameAttribute>();
            if (entityNameAttribute != null)
            {
                return entityNameAttribute.EntityName.ToLower();
            }

            // Si no tiene el atributo, usar la conversión por defecto
            return ConvertTypeNameToEntityKey(type.Name);
        }

        /// <summary>
        /// Convierte el nombre del tipo a una clave de entidad (ej: "Juegos" -> "juegos")
        /// </summary>
        private string ConvertTypeNameToEntityKey(string typeName)
        {
            // Convertir PascalCase a camelCase
            if (string.IsNullOrEmpty(typeName)) return typeName;
            
            return char.ToLower(typeName[0]) + typeName[1..];
        }

        public Dictionary<string, Type> GetValidEntityTypes()
        {
            return new Dictionary<string, Type>(_validEntityTypes);
        }

        /// <summary>
        /// Registra manualmente un tipo de entidad (opcional, para casos especiales)
        /// </summary>
        public void RegisterEntityType(string entityType, Type entityClass)
        {
            if (string.IsNullOrWhiteSpace(entityType))
                throw new ArgumentException("El tipo de entidad no puede estar vacío");

            if (entityClass == null)
                throw new ArgumentException("El tipo de clase no puede ser null");

            var key = entityType.ToLower();
            if (_validEntityTypes.ContainsKey(key))
                throw new Exception($"El tipo de entidad '{entityType}' ya está registrado. Sobrescribiendo.");
            
            _validEntityTypes[key] = entityClass;
        }

        public bool IsValidEntityType(string entityType)
        {
            return _validEntityTypes.ContainsKey(entityType.ToLower());
        }

        public Type? GetEntityType(string entityType)
        {
            return _validEntityTypes.TryGetValue(entityType.ToLower(), out var type) ? type : null;
        }
    }
} 
