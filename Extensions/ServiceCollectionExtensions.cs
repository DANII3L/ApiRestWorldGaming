using ApiRestWorldGaming.Services;
using ApiRestWorldGaming.Services.Interface;
using ApiRestWorldGaming.Interface;
using ApiRestWorldGaming.Security.Hashing;
using ApiRestWorldGaming.Validators;
using Microsoft.Extensions.Configuration;

namespace ApiRestWorldGaming.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {   
            // Registrar HttpContextAccessor para acceder al contexto HTTP
            services.AddHttpContextAccessor();

            // Registrar el servicio de manejo de peticiones
            services.AddScoped<IRequestService, RequestService>();
            
            // Registrar el servicio de contexto de usuario
            services.AddScoped<IUserContextService, UserContextService>();

            services.AddSingleton<IPasswordArgon2, PasswordHasher>();
            services.AddTransient<IAuth, AuthService>();
            
            // Registrar HttpClient para servicios externos
            services.AddHttpClient();
            
            // Registrar el servicio de datos usando LibraryDBApi
            services.AddScoped<IDataService, DataService>();
            
            // Registrar la configuración de servicios dinámicos
            services.AddSingleton<IDynamicServiceConfiguration, DynamicServiceConfiguration>();
            
            // Registrar el servicio dinámico
            services.AddScoped<IDynamicService, DynamicService>();
            
            // Registrar el servicio de filtros dinámicos
            services.AddScoped<DynamicFilterService>();
            
            // Registrar servicios auxiliares para objetos dinámicos
            services.AddScoped<JsonConverterService>();
            services.AddScoped<DynamicObjectCreatorService>();

            // Registrar servicios específicos de entidades
            services.AddScoped<IJuegosService, JuegosService>();
            services.AddScoped<IPaletasJuegoService, PaletasJuegoService>();
            services.AddScoped<ICategoriasJuegosService, CategoriasJuegosService>();
            services.AddScoped<ITorneosService, TorneosService>();
            services.AddScoped<IEquipoService, EquipoService>();
            services.AddScoped<IEstadisticasEquipoService, EstadisticasEquipoService>();
            services.AddScoped<IEstadisticasJugadorService, EstadisticasJugadorService>();
            services.AddScoped<IJugadorEquipoService, JugadorEquipoService>();

            // Registrar servicio de validación (validadores estáticos)
            services.AddScoped<IValidatorService, ValidatorService>();

            // Registrar el servicio de almacenamiento de imágenes
            var storageType = configuration["Storage:Type"] ?? "Local";
            
            if (storageType.Equals("Azure", StringComparison.OrdinalIgnoreCase))
            {
                services.AddScoped<IStorageService, AzureStorageService>();
                //services.AddScoped<AzureStorageInitializer>();
            }
            else
            {
                services.AddScoped<IStorageService, LocalStorageService>();
            }

            return services;
        }
    }
} 
