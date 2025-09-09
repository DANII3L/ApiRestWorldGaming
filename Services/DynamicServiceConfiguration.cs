using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;

namespace ApiRestWorldGaming.Services
{
    /// <summary>
    /// Configuración de servicios dinámicos con tipos de entidades
    /// </summary>
    public class DynamicServiceConfiguration : IDynamicServiceConfiguration
    {
        private readonly Dictionary<string, Type> _validEntityTypes;
        private readonly ILogger<DynamicServiceConfiguration> _logger;

        public DynamicServiceConfiguration(ILogger<DynamicServiceConfiguration> logger)
        {
            _logger = logger;
            _validEntityTypes = new Dictionary<string, Type>
            {
                { "usuarios", typeof(UsuarioDto) },
                { "persona", typeof(Persona) },
                { "empresa", typeof(Empresa) },
                { "entidad", typeof(Entidad) },
                { "cliente", typeof(Cliente) },
                { "clientePersona", typeof(ClientePersona) },
                { "contacto", typeof(Contacto) } 
            };
        }

        public Dictionary<string, Type> GetValidEntityTypes()
        {
            return new Dictionary<string, Type>(_validEntityTypes);
        }

        public void RegisterEntityType(string entityType, Type entityClass)
        {
            if (string.IsNullOrWhiteSpace(entityType))
                throw new ArgumentException("El tipo de entidad no puede estar vacío");

            if (entityClass == null)
                throw new ArgumentException("El tipo de clase no puede ser null");

            var key = entityType.ToLower();
            if (_validEntityTypes.ContainsKey(key))
            {
                _logger.LogWarning("El tipo de entidad '{EntityType}' ya está registrado. Sobrescribiendo.", entityType);
            }

            _validEntityTypes[key] = entityClass;
            _logger.LogInformation("Nuevo tipo de entidad registrado: {EntityType} -> {EntityClass}", entityType, entityClass.Name);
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
