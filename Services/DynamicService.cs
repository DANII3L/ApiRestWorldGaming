using ApiRestWorldGaming.Models;
using ApiRestWorldGaming.Models.Dtos;
using ApiRestWorldGaming.Services.Interface;
using System.Reflection;
using System.Text.Json;

namespace ApiRestWorldGaming.Services
{
    public class DynamicService : IDynamicService
    {
        private readonly IDataService _dataService;
        private readonly IRequestService _requestService;
        private readonly IDynamicServiceConfiguration _configuration;
        private readonly DynamicFilterService _filterService;
        private readonly DynamicObjectCreatorService _objectCreator;

        public DynamicService(IDataService dataService, IRequestService requestService, IDynamicServiceConfiguration configuration, DynamicFilterService filterService, DynamicObjectCreatorService objectCreator)
        {
            _dataService = dataService;
            _requestService = requestService;
            _configuration = configuration;
            _filterService = filterService;
            _objectCreator = objectCreator;
        }

        /// <summary>
        /// Ejecuta operaciones dinámicas sobre entidades
        /// </summary>
        public async Task<PagedResult<T>> ExecuteMethodDynamicAsync<T>(DynamicRequestDto request)
        {
            var entityType = request.EntityType;
            var parameters = _filterService.parametersDynamic(request.Parameters);

            ValidateEntityType(entityType);
            var result = await ExecuteProcedureAsync(entityType, request.Operation, parameters, request.ProcedureSuffix);
            
            // Validar si la operación falló y lanzar excepción
            if (!result.Success)
            {
                throw new Exception($"Error al ejecutar {request.Operation} en {entityType}: {result.Message}");
            }
            
            ValidateResult(result.Data, entityType);

            return CreatePagedResult<T>(result.Data);
        }


        /// <summary>
        /// Valida el tipo de entidad
        /// </summary>
        private void ValidateEntityType(string entityType)
        {
            if (string.IsNullOrWhiteSpace(entityType))
                throw new ArgumentException("El tipo de entidad no puede estar vacío");

            var type = _configuration.GetEntityType(entityType);
            if (type == null)
                throw new ArgumentException($"Tipo de entidad '{entityType}' no válido");
        }

        /// <summary>
        /// Valida el resultado de la operación
        /// </summary>
        private void ValidateResult(object? result, string entityType)
        {
            if (result == null)
                throw new Exception($"No se obtuvo resultado al procesar {entityType}");
        }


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
                return ConvertStoredProcedureResultToApiResponse(storedProcedureResult!);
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
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Método helper para ejecutar procedimientos de forma genérica
        /// </summary>
        private async Task<ApiResponse<object>> ExecuteProcedureAsync(string entityType, string operation, object? model = null, string? procedureSuffix = null) => 
            await (operation == "upsert" && model is IEnumerable<object> models ? ExecuteMethodMultipleDynamicAsync(operation, models) : ExecuteMethodDynamicAsync(entityType, operation, model, procedureSuffix));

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

                var entityTypeFromDict = _configuration.GetEntityType(entityTypeKey);
                if (entityTypeFromDict == null)
                    throw new ArgumentException($"Tipo de entidad '{entityTypeKey}' no encontrado.");

                var procedureName = $"crud_{operation}_{entityTypeKey.ToLower()}";
                var processedModel = ConvertDictionaryToAnonymousObject(entityData);

                var result = await CreateBodyProcedureAsync(entityTypeFromDict, procedureName, processedModel);

                if (!result.Success)
                    throw new Exception($"Error al ejecutar {operation} en {entityTypeKey}: {result.Message}");

                return result.Data ?? new object();
            }
            else
                throw new ArgumentException("Cada elemento del array debe ser un diccionario con una sola clave (el tipo de entidad).");
        }

        private async Task<ApiResponse<object>> ExecuteMethodDynamicAsync(string entityType, string operation, object? model, string? procedureSuffix = null)
        {
            // Lógica normal (un solo modelo)
            var entityTypeFromDictSingle = _configuration.GetEntityType(entityType);
            if (entityTypeFromDictSingle == null)
                throw new ArgumentException($"Tipo de entidad '{entityType}' no encontrado en ValidEntityTypes");

            // Construir el nombre del procedimiento con el sufijo si está disponible
            var baseEntityType = entityType.ToLower();
            var procedureNameSingle = string.IsNullOrEmpty(procedureSuffix) 
                ? $"crud_{operation}_{baseEntityType}"
                : $"crud_{operation}_{procedureSuffix}";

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
                return _objectCreator.CreateAnonymousObject(dict);
            }

            return model;
        }


        /// <summary>
        /// Crea un PagedResult desde los datos de la respuesta
        /// </summary>
        private PagedResult<T> CreatePagedResult<T>(object? data)
        {
            var paginationParams = GetPaginationParametersFromRequestService();
            var pagedResult = new PagedResult<T>
            {
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize
            };

            // Extraer datos y totalRecords del objeto de respuesta
            var (actualData, totalRecords) = ExtractDataAndTotalRecords(data);

            // Procesar datos según su tipo
            if (actualData is IEnumerable<T> enumerableData)
            {
                pagedResult.ListFind = enumerableData;
                pagedResult.TotalRecords = totalRecords ?? enumerableData.Count();
            }
            else if (actualData is IEnumerable<object> objectData)
            {
                pagedResult.ListFind = objectData.Cast<T>();
                pagedResult.TotalRecords = totalRecords ?? objectData.Count();
            }
            else
            {
                pagedResult.ListFind = new List<T>();
                pagedResult.TotalRecords = totalRecords ?? 0;
            }

            return pagedResult;
        }

        /// <summary>
        /// Extrae datos y totalRecords del objeto de respuesta
        /// </summary>
        private (object? data, int? totalRecords) ExtractDataAndTotalRecords(object? responseData)
        {
            if (responseData?.GetType().GetProperty("Data") != null && responseData.GetType().GetProperty("TotalRecords") != null)
            {
                var dataProperty = responseData.GetType().GetProperty("Data");
                var totalRecordsProperty = responseData.GetType().GetProperty("TotalRecords");

                var actualData = dataProperty?.GetValue(responseData);
                var totalRecords = totalRecordsProperty?.GetValue(responseData);

                return (actualData, totalRecords != null ? Convert.ToInt32(totalRecords) : null);
            }

            return (responseData, null);
        }

        /// <summary>
        /// Obtiene los parámetros de paginación del RequestService
        /// </summary>
        private ModelPaginacion GetPaginationParametersFromRequestService()
        {
            try
            {
                return _requestService.GetPaginationParameters() ?? new ModelPaginacion();
            }
            catch
            {
                return new ModelPaginacion();
            }
        }

    }
}
