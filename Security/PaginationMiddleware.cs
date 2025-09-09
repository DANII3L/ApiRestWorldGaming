using System.Text.Json;

namespace ApiRestWorldGaming.Security
{
    /// <summary>
    /// Middleware que extrae automáticamente parámetros de paginación del body JSON de peticiones POST
    /// </summary>
    public class PaginationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PaginationMiddleware> _logger;

        public PaginationMiddleware(RequestDelegate next, ILogger<PaginationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Solo procesar si es POST o PUT
            if (context.Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase) ||
                context.Request.Method.Equals("PUT", StringComparison.OrdinalIgnoreCase))
            {
                await ExtractPaginationFromBody(context);
            }

            await _next(context);
        }

        private async Task ExtractPaginationFromBody(HttpContext context)
        {
            try
            {
                // Habilitar buffering para poder leer el body múltiples veces
                context.Request.EnableBuffering();
                
                // Leer el body
                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                var bodyContent = await reader.ReadToEndAsync();

                if (!string.IsNullOrEmpty(bodyContent))
                {
                    var jsonDoc = JsonDocument.Parse(bodyContent);
                    var root = jsonDoc.RootElement;

                    // Extraer parámetros de paginación si existen
                    int? pageNumber = null;
                    int? pageSize = null;
                    string? filter = null;

                    if (root.TryGetProperty("pageNumber", out var pageNumberProp) && 
                        pageNumberProp.ValueKind == JsonValueKind.Number)
                    {
                        pageNumber = pageNumberProp.GetInt32();
                    }

                    if (root.TryGetProperty("pageSize", out var pageSizeProp) && 
                        pageSizeProp.ValueKind == JsonValueKind.Number)
                    {
                        pageSize = pageSizeProp.GetInt32();
                    }

                    if (root.TryGetProperty("Filter", out var filterProp))
                    {
                        if (filterProp.ValueKind == JsonValueKind.String)
                        {
                            filter = filterProp.GetString();
                        }
                        else if (filterProp.ValueKind == JsonValueKind.Null)
                        {
                            filter = null;
                        }
                    }

                    // Si se encontraron parámetros de paginación, agregarlos al QueryString
                    if (pageNumber.HasValue || pageSize.HasValue || !string.IsNullOrEmpty(filter))
                    {
                        var queryBuilder = new QueryString();
                        
                        if (pageNumber.HasValue)
                        {
                            queryBuilder = queryBuilder.Add("pageNumber", pageNumber.Value.ToString());
                        }
                        if (pageSize.HasValue)
                        {
                            queryBuilder = queryBuilder.Add("pageSize", pageSize.Value.ToString());
                        }
                        if (!string.IsNullOrEmpty(filter))
                        {
                            queryBuilder = queryBuilder.Add("filter", filter);
                        }
                        
                        // Combinar con query existente
                        var existingQuery = context.Request.QueryString;
                        var newQuery = existingQuery.HasValue ? 
                            existingQuery.Value + "&" + queryBuilder.Value?.TrimStart('?') : 
                            queryBuilder.Value;
                        
                        context.Request.QueryString = new QueryString(newQuery);
                    }
                }

                // Resetear la posición del body para que otros middlewares puedan leerlo
                context.Request.Body.Position = 0;
            }
            catch (Exception ex)
            {
                context.Request.Body.Position = 0;
            }
        }
    }
} 
