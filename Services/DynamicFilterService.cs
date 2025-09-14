using ApiRestWorldGaming.Models.Dtos;
using System.Text.Json;

namespace ApiRestWorldGaming.Services
{
    /// <summary>
    /// Servicio para manejar filtros dinámicos de forma legible
    /// </summary>
    public class DynamicFilterService
    {
        /// <summary>
        /// Convierte parámetros a Dictionary<string, object> para máxima flexibilidad
        /// </summary>
        public Dictionary<string, object>? ConvertToDictionary(object? parameters)
        {
            if (parameters == null) return null;

            try
            {
                // Si ya es un Dictionary, retornarlo directamente
                if (parameters is Dictionary<string, object> dict)
                {
                    return dict;
                }

                // Si es un string JSON, deserializarlo
                string jsonString;
                if (parameters is string strParams)
                {
                    jsonString = strParams;
                }
                else
                {
                    jsonString = JsonSerializer.Serialize(parameters);
                }

                // Deserializar a Dictionary
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    IgnoreNullValues = true
                };

                var result = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonString, options);
                
                return result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// Valida que los parámetros no contengan propiedades de paginación
        /// </summary>
        public object? ValidateAndCleanParameters(object? parameters)
        {
            if (parameters == null) return null;

            try
            {
                // Si es un JsonElement, convertirlo a objeto
                if (parameters is JsonElement jsonElement)
                {
                    parameters = ConvertJsonElementToObject(jsonElement);
                }

                // Si es un diccionario, remover propiedades de paginación
                if (parameters is Dictionary<string, object> dict)
                {
                    var cleanDict = new Dictionary<string, object>(dict);
                    
                    // Remover propiedades de paginación
                    cleanDict.Remove("pageNumber");
                    cleanDict.Remove("pageSize");
                    cleanDict.Remove("filter");
                    
                    return cleanDict;
                }

                return parameters;
            }
            catch (Exception ex)
            {
                return parameters;
            }
        }

        /// <summary>
        /// Convierte JsonElement a objeto nativo
        /// </summary>
        private object ConvertJsonElementToObject(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.Object => ConvertJsonObjectToDictionary(element),
                JsonValueKind.Array => ConvertJsonArrayToList(element),
                JsonValueKind.String => element.GetString()!,
                JsonValueKind.Number => element.TryGetInt32(out var intValue) ? intValue : element.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null!,
                _ => element.ToString()
            };
        }

        private Dictionary<string, object> ConvertJsonObjectToDictionary(JsonElement element)
        {
            var dict = new Dictionary<string, object>();
            foreach (var property in element.EnumerateObject())
            {
                dict[property.Name] = ConvertJsonElementToObject(property.Value);
            }
            return dict;
        }

        private List<object> ConvertJsonArrayToList(JsonElement element)
        {
            var list = new List<object>();
            foreach (var item in element.EnumerateArray())
            {
                list.Add(ConvertJsonElementToObject(item));
            }
            return list;
        }

        /// <summary>
        /// Procesa la operación select con múltiples pasos
        /// </summary>
        public object parametersDynamic(object? Parameters)
        {
            var cleanParameters = ValidateAndCleanParameters(Parameters);
            
            return ConvertToDictionary(cleanParameters);
        }
    }
} 
