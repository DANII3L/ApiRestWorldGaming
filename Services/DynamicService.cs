using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;
using System.Reflection;

namespace ApiRestWorldGaming.Services
{
    public class DynamicService : IDynamicService
    {
        private readonly IDataService _dataService;
        private readonly ILogger<DynamicService> _logger;
        private readonly IRequestService _requestService;
        private readonly IDynamicServiceConfiguration _configuration;

        // Cache para métodos genéricos de EjecutarProcedimientoAsync
        private static readonly Dictionary<Type, MethodInfo> _cachedGenericMethods = new();
        private static readonly object _cacheLock = new object();

        public DynamicService(IDataService dataService, ILogger<DynamicService> logger, IRequestService requestService, IDynamicServiceConfiguration configuration)
        {
            _dataService = dataService;
            _logger = logger;
            _requestService = requestService;
            _configuration = configuration;
        }

        /// <summary>
        /// Método optimizado que usa el helper para reducir duplicación
        /// </summary>
        public async Task<PagedResult<T>> ExecuteMethodDynamicAsync<T>(string entityType, string operation, object? model = null)
        {
            try
            {
                ValidateEntityType(entityType);
                var result = await ExecuteProcedureAsync(entityType, operation, model);
                ValidateResult(result.Data, entityType);

                return CreatePagedResult<T>(result.Data);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public IEnumerable<string> GetValidEntityTypes()
        {
            return _configuration.GetValidEntityTypes().Keys;
        }

        public Type? GetEntityType(string entityType)
        {
            return _configuration.GetEntityType(entityType);
        }

        /// <summary>
        /// Método para obtener estadísticas de uso
        /// </summary>
        public Dictionary<string, object> GetServiceInfo()
        {
            var ValidateEntityType = _configuration.GetValidEntityTypes();
            return new Dictionary<string, object>
            {
                { "ValidEntityTypes", ValidateEntityType.ToList() },
                { "TotalEntityTypes", ValidateEntityType.Count },
                { "ServiceName", nameof(DynamicService) }
            };
        }

        #region Métodos de Validación

        /// <summary>
        /// Valida el tipo de entidad y retorna el tipo encontrado
        /// </summary>
        private Type ValidateEntityType(string entityType)
        {
            if (string.IsNullOrWhiteSpace(entityType))
                throw new ArgumentException("El tipo de entidad no puede estar vacío");

            var type = GetEntityType(entityType);
            if (type == null)
                throw new ArgumentException($"Tipo de entidad '{entityType}' no válido. Tipos válidos: {string.Join(", ", GetValidEntityTypes())}");

            return type;
        }

        /// <summary>
        /// Valida el resultado de la operación
        /// </summary>
        private void ValidateResult(object? result, string entityType)
        {
            if (result == null)
                throw new Exception($"No se obtuvo resultado al procesar {entityType}");

            // Validar que el resultado tenga las propiedades esperadas
            var resultType = result.GetType();
            var expectedProperties = new[] { "EntidadId", "Nombre" };

            foreach (var propName in expectedProperties)
            {
                var property = resultType.GetProperty(propName);
                if (property != null)
                {
                    var value = property.GetValue(result);
                    if (propName == "EntidadId" && (value == null || Convert.ToInt32(value) <= 0))
                    {
                        _logger.LogWarning("El resultado para {EntityType} no tiene un ID válido", entityType);
                    }
                }
            }
        }
        #endregion


        /// <summary>
        /// Metodo para crear el body de la respuesta del procedimiento
        /// </summary>
        private async Task<ApiResponse<object>> CreateBodyProcedureAsync(Type entityType, string procedureName, object? modelParameters = null)
        {
            try
            {
                // Obtener el método correcto según si hay parámetros o no
                var method = modelParameters == null ?
                    typeof(IDataService).GetMethod("EjecutarProcedimientoAsync", new Type[] { typeof(string) }) :
                    typeof(IDataService).GetMethod("EjecutarProcedimientoAsync", new Type[] { typeof(string), typeof(object) });

                if (method == null)
                    throw new InvalidOperationException($"No se pudo encontrar el método EjecutarProcedimientoAsync para {(modelParameters == null ? "sin modelo de parámetros" : "con modelo parámetros")}");

                var genericMethod = method.MakeGenericMethod(entityType);

                var taskResult = modelParameters == null ?
                    genericMethod.Invoke(_dataService, new object[] { procedureName }) :
                    genericMethod.Invoke(_dataService, new object[] { procedureName, modelParameters });

                // Esperar la tarea y obtener el resultado
                await (Task)taskResult!;
                var storedProcedureResult = taskResult!.GetType().GetProperty("Result")!.GetValue(taskResult);

                // Convertir StoredProcedureResult a ApiResponse
                return ConvertStoredProcedureResultToApiResponse(storedProcedureResult);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error en la invocación del método: {ex.Message}");
            }
        }

        /// <summary>
        /// Convierte StoredProcedureResult a ApiResponse usando reflection
        /// </summary>
        private ApiResponse<object> ConvertStoredProcedureResultToApiResponse(object storedProcedureResult)
        {
            try
            {
                var resultType = storedProcedureResult.GetType();

                // Obtener las propiedades usando reflection
                var successProperty = resultType.GetProperty("IsSuccess");
                var messageProperty = resultType.GetProperty("Message");
                var dataProperty = resultType.GetProperty("Data");

                if (successProperty == null || messageProperty == null || dataProperty == null)
                    throw new InvalidOperationException("No se pudieron encontrar las propiedades esperadas en StoredProcedureResult");

                var success = (bool)successProperty.GetValue(storedProcedureResult)!;
                var message = (string?)messageProperty.GetValue(storedProcedureResult);
                var data = dataProperty.GetValue(storedProcedureResult);

                // Crear un objeto que contenga tanto los datos como el TotalRecords
                var responseData = new
                {
                    Data = data,
                    TotalRecords = GetTotalRecordsFromResult(storedProcedureResult)
                };

                return new ApiResponse<object>
                {
                    Success = success,
                    Message = message,
                    Data = responseData
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error en la conversión de resultado: {ex.Message}");
            }
        }

        /// <summary>
        /// Extrae el TotalRecords del StoredProcedureResult
        /// </summary>
        private int GetTotalRecordsFromResult(object storedProcedureResult)
        {
            try
            {
                var resultType = storedProcedureResult.GetType();
                var totalRecordsProperty = resultType.GetProperty("TotalRecords");

                if (totalRecordsProperty != null)
                {
                    var totalRecords = totalRecordsProperty.GetValue(storedProcedureResult);
                    if (totalRecords != null)
                        return Convert.ToInt32(totalRecords);
                }

                return 0;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        /// <summary>
        /// Método helper para ejecutar procedimientos de forma genérica
        /// </summary>
        private async Task<ApiResponse<object>> ExecuteProcedureAsync(string entityType, string operation, object? model = null) => 
            await (operation == "upsert" && model is IEnumerable<object> models ? ExecuteMethodMultipleDynamicAsync(operation, models) : ExecuteMethodDynamicAsync(entityType, operation, model));

        private async Task<ApiResponse<object>> ExecuteMethodMultipleDynamicAsync(string operation, IEnumerable<object> models)
        {
            try
            {
                var results = new List<object>();
                foreach (var item in models)
                    results.Add(await ExecuteItemsMultipleDynamicAsync(item, operation));

                return new ApiResponse<object> { Success = true, Data = results, Message = "Upsert múltiple exitoso" };
            }
            catch (Exception ex)
            {
                throw new Exception("Error en upsert múltiple, se hizo rollback: " + ex.Message, ex);
            }
        }

        private async Task<object> ExecuteItemsMultipleDynamicAsync(object? item, string operation)
        {
            if (item is Dictionary<string, object> dict && dict.Count == 1)
            {
                var entityTypeKey = dict.Keys.First();
                var entityData = dict[entityTypeKey];

                var entityTypeFromDict = GetEntityType(entityTypeKey);
                if (entityTypeFromDict == null)
                    throw new ArgumentException($"Tipo de entidad '{entityTypeKey}' no encontrado.");

                var procedureName = $"crud_{operation}_{entityTypeKey.ToLower()}";
                var processedModel = ConvertDictionaryToAnonymousObject(entityData);

                var result = await CreateBodyProcedureAsync(entityTypeFromDict, procedureName, processedModel);

                if (!result.Success)
                    throw new Exception($"Error al ejecutar {operation} en {entityTypeKey}: {result.Message}");

                return result.Data;
            }
            else
                throw new ArgumentException("Cada elemento del array debe ser un diccionario con una sola clave (el tipo de entidad).");
        }

        private async Task<ApiResponse<object>> ExecuteMethodDynamicAsync(string entityType, string operation, object? model)
        {
            // Lógica normal (un solo modelo)
            var entityTypeFromDictSingle = GetEntityType(entityType);
            if (entityTypeFromDictSingle == null)
                throw new ArgumentException($"Tipo de entidad '{entityType}' no encontrado en ValidEntityTypes");

            var procedureNameSingle = $"crud_{operation}_{entityType.ToLower()}";

            // Convertir Dictionary a objeto anónimo si es necesario
            var processedModelSingle = ConvertDictionaryToAnonymousObject(model);

            // Ejecutar con el tipo específico para que la librería retorne el modelo correcto
            var resultSingle = await CreateBodyProcedureAsync(entityTypeFromDictSingle, procedureNameSingle, processedModelSingle);

            if (!resultSingle.Success)
                throw new Exception($"Error al ejecutar {operation} en {entityType}: {resultSingle.Message}");

            return resultSingle;
        }

        /// <summary>
        /// Convierte Dictionary a objeto anónimo para compatibilidad con procedimientos almacenados
        /// </summary>
        private object? ConvertDictionaryToAnonymousObject(object? model)
        {
            if (model is Dictionary<string, object> dict && dict.Any())
            {
                // Crear un objeto anónimo dinámicamente
                var properties = dict.Select(kvp => new { Name = kvp.Key, Value = kvp.Value }).ToArray();

                // Usar ExpandoObject para crear un objeto dinámico
                var expando = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                foreach (var prop in properties) expando[prop.Name] = prop.Value;

                return expando;
            }

            return model;
        }

        /// <summary>
        /// Crea un PagedResult desde los datos de la respuesta
        /// </summary>
        private PagedResult<T> CreatePagedResult<T>(object? data)
        {
            var pagedResult = new PagedResult<T>();

            // Obtener parámetros de paginación del RequestService
            var paginationParams = GetPaginationParametersFromRequestService();
            pagedResult.PageNumber = paginationParams.PageNumber;
            pagedResult.PageSize = paginationParams.PageSize;

            // Verificar si data es un objeto que contiene Data y TotalRecords
            if (data != null && data.GetType().GetProperty("Data") != null && data.GetType().GetProperty("TotalRecords") != null)
            {
                var dataProperty = data.GetType().GetProperty("Data");
                var totalRecordsProperty = data.GetType().GetProperty("TotalRecords");

                var actualData = dataProperty?.GetValue(data);
                var totalRecords = totalRecordsProperty?.GetValue(data);

                if (actualData is IEnumerable<T> enumerableData)
                {
                    pagedResult.ListFind = enumerableData;
                    pagedResult.TotalRecords = totalRecords != null ? Convert.ToInt32(totalRecords) : enumerableData.Count();
                }
                else if (actualData is IEnumerable<object> objectData)
                {
                    // Convertir IEnumerable<object> a IEnumerable<T> si es posible
                    var convertedData = objectData.Cast<T>();
                    pagedResult.ListFind = convertedData;
                    pagedResult.TotalRecords = totalRecords != null ? Convert.ToInt32(totalRecords) : objectData.Count();
                }
                else
                {
                    pagedResult.ListFind = new List<T>();
                    pagedResult.TotalRecords = totalRecords != null ? Convert.ToInt32(totalRecords) : 0;
                }
            }
            else
            {
                // Fallback para el caso anterior (sin TotalRecords del procedimiento)
                if (data is IEnumerable<T> enumerableData)
                {
                    pagedResult.ListFind = enumerableData;
                    pagedResult.TotalRecords = enumerableData.Count();
                }
                else if (data is IEnumerable<object> objectData)
                {
                    // Convertir IEnumerable<object> a IEnumerable<T> si es posible
                    var convertedData = objectData.Cast<T>();
                    pagedResult.ListFind = convertedData;
                    pagedResult.TotalRecords = objectData.Count();
                }
                else
                {
                    pagedResult.ListFind = new List<T>();
                    pagedResult.TotalRecords = 0;
                }
            }

            return pagedResult;
        }

        /// <summary>
        /// Obtiene los parámetros de paginación del RequestService
        /// </summary>
        private ModelPaginacion GetPaginationParametersFromRequestService()
        {
            try
            {
                var paginationParams = _requestService.GetPaginationParameters();
                return paginationParams ?? new ModelPaginacion();
            }
            catch (Exception ex)
            {
                return new ModelPaginacion();
            }
        }

        /// <summary>
        /// Limpia el cache de métodos genéricos
        /// </summary>
        public void ClearCache()
        {
            lock (_cacheLock)
                _cachedGenericMethods.Clear();
        }

        /// <summary>
        /// Obtiene estadísticas del cache
        /// </summary>
        public Dictionary<string, object> GetCacheStatistics()
        {
            lock (_cacheLock)
                return new Dictionary<string, object>
                {
                    { "CachedMethodsCount", _cachedGenericMethods.Count },
                    { "CachedTypes", _cachedGenericMethods.Keys.Select(t => t.Name).ToList() },
                    { "CacheSize", _cachedGenericMethods.Count * 8 } // Estimación aproximada (8 bytes por método)
                };
        }

        /// <summary>
        /// Obtiene información extendida del servicio incluyendo estadísticas de cache
        /// </summary>
        public Dictionary<string, object> GetExtendedServiceInfo()
        {
            var baseInfo = GetServiceInfo();
            var cacheStats = GetCacheStatistics();

            return baseInfo.Concat(cacheStats)
                          .ToDictionary(x => x.Key, x => x.Value);
        }
    }
}
