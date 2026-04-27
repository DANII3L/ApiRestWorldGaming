using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Services.Interface;
using System.Text.Json;

namespace ApiRestWorldGaming.Services
{
    /// <summary>
    /// Servicio para manejar automáticamente los parámetros de las peticiones HTTP
    /// </summary>
    public class RequestService : IRequestService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RequestService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public ModelPaginacion? GetPaginationParameters()
        {
            var pageNumber = GetParameter("pageNumber", (int?)null);
            var pageSize = GetParameter("pageSize", (int?)null);
            var filter = GetParameter("filter", "");

            var result = new ModelPaginacion
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Filter = filter
            };

            return result;
        }

        /// <summary>
        /// Establece parámetros de paginación directamente desde un objeto
        /// </summary>
        public void SetPaginationParameters(int? pageNumber, int? pageSize, string? filter)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return;

            // Crear un QueryString temporal con los parámetros de paginación
            var queryBuilder = new QueryString();
            
            if (pageNumber.HasValue)
                queryBuilder = queryBuilder.Add("pageNumber", pageNumber.Value.ToString());
            if (pageSize.HasValue)
                queryBuilder = queryBuilder.Add("pageSize", pageSize.Value.ToString());
            if (!string.IsNullOrEmpty(filter))
                queryBuilder = queryBuilder.Add("filter", filter);
            
            // Combinar con query existente
            var existingQuery = context.Request.QueryString;
            var newQuery = existingQuery.HasValue ? 
                existingQuery.Value + "&" + queryBuilder.Value?.TrimStart('?') : 
                queryBuilder.Value;
            
            context.Request.QueryString = new QueryString(newQuery);
        }



        public T GetParameter<T>(string name, T? defaultValue = default)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null)
                return defaultValue ?? default!;

            // 1. Query string
            var queryValue = context.Request.Query[name].ToString();
            if (!string.IsNullOrEmpty(queryValue))
            {
                try
                {
                    return (T)ChangeTypeNullable(queryValue, typeof(T));
                }
                catch { }
            }

            // 2. Route values
            if (context.Request.RouteValues.TryGetValue(name, out var routeValue) && routeValue != null)
            {
                try
                {
                    return (T)ChangeTypeNullable(routeValue.ToString(), typeof(T));
                }
                catch { }
            }

            return defaultValue;
        }

        // Método auxiliar para soportar conversiones a tipos nullable
        private static object ChangeTypeNullable(object value, Type conversionType)
        {
            if (conversionType == null)
                throw new ArgumentNullException(nameof(conversionType));

            if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                if (value == null)
                    return null;
                conversionType = Nullable.GetUnderlyingType(conversionType);
            }
            return Convert.ChangeType(value, conversionType);
        }

        public string GetSearchFilter()
        {
            return GetParameter("filter", "");
        }
    }
} 
