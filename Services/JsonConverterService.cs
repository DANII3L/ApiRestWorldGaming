using System.Text.Json;

namespace ApiRestWorldGaming.Services
{
    /// <summary>
    /// Servicio para manejar conversiones de JSON y objetos dinámicos
    /// </summary>
    public class JsonConverterService
    {
        /// <summary>
        /// Convierte JsonElement a objeto nativo
        /// </summary>
        public object ConvertJsonElementToObject(JsonElement element)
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
        /// Determina el tipo de propiedad basado en el valor
        /// </summary>
        public Type GetPropertyType(object value)
        {
            if (value == null) return typeof(object);
            
            var valueType = value.GetType();
            
            return valueType switch
            {
                var t when t == typeof(int) || t == typeof(long) => typeof(int),
                var t when t == typeof(double) || t == typeof(float) || t == typeof(decimal) => typeof(double),
                var t when t == typeof(bool) => typeof(bool),
                var t when t == typeof(string) => typeof(string),
                var t when t == typeof(DateTime) => typeof(DateTime),
                _ => typeof(object)
            };
        }

        /// <summary>
        /// Convierte un valor al tipo de propiedad especificado
        /// </summary>
        public object ConvertValueToPropertyType(object value, Type targetType)
        {
            if (value == null) return null!;
            
            try
            {
                if (targetType == typeof(object) || targetType.IsAssignableFrom(value.GetType()))
                    return value;
                    
                return targetType switch
                {
                    var t when t == typeof(int) => ConvertToInt(value),
                    var t when t == typeof(double) => ConvertToDouble(value),
                    var t when t == typeof(bool) => ConvertToBool(value),
                    _ => value
                };
            }
            catch
            {
                return value;
            }
        }

        private static object ConvertToInt(object value)
        {
            return value switch
            {
                double d => (int)d,
                string s when int.TryParse(s, out var intVal) => intVal,
                _ => value
            };
        }

        private static object ConvertToDouble(object value)
        {
            return value switch
            {
                int i => (double)i,
                string s when double.TryParse(s, out var doubleVal) => doubleVal,
                _ => value
            };
        }

        private static object ConvertToBool(object value)
        {
            return value switch
            {
                string s when bool.TryParse(s, out var boolVal) => boolVal,
                _ => value
            };
        }
    }
}
