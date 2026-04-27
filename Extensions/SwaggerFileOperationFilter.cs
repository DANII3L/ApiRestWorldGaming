using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;
using System.Reflection;

namespace ApiRestWorldGaming.Extensions
{
    /// <summary>
    /// Filtro para manejar correctamente los parámetros [FromForm] con IFormFile en Swagger
    /// </summary>
    public class SwaggerFileOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            try
            {
                var formFileType = typeof(IFormFile);
                
                // Verificar si hay algún parámetro IFormFile
                var hasFormFile = context.ApiDescription.ActionDescriptor.Parameters
                    .Any(p => IsFormFileType(p.ParameterType, formFileType));

                if (!hasFormFile)
                    return;

                // Limpiar parámetros existentes que puedan causar conflictos
                operation.Parameters?.Clear();

                // Crear el esquema de contenido multipart/form-data
                var properties = new Dictionary<string, OpenApiSchema>();

                // Procesar todos los parámetros
                foreach (var parameter in context.ApiDescription.ParameterDescriptions)
                {
                    try
                    {
                        var paramType = parameter.ModelMetadata?.ModelType;
                        if (paramType == null) continue;

                        // Verificar si es IFormFile
                        if (IsFormFileType(paramType, formFileType))
                        {
                            // Agregar archivo al esquema
                            properties[parameter.Name] = new OpenApiSchema
                            {
                                Type = "string",
                                Format = "binary",
                                Description = $"Archivo {parameter.Name}"
                            };
                        }
                        else if (parameter.Source?.Id == "Form" && !IsFormFileType(paramType, formFileType))
                        {
                            // Procesar modelo complejo (como Equipo) usando reflexión
                            AddModelProperties(paramType, properties, context);
                        }
                    }
                    catch
                    {
                        // Ignorar errores en parámetros individuales
                        continue;
                    }
                }

                // Configurar el request body solo si hay propiedades
                if (properties.Any())
                {
                    operation.RequestBody = new OpenApiRequestBody
                    {
                        Content = new Dictionary<string, OpenApiMediaType>
                        {
                            ["multipart/form-data"] = new OpenApiMediaType
                            {
                                Schema = new OpenApiSchema
                                {
                                    Type = "object",
                                    Properties = properties
                                }
                            }
                        },
                        Required = true
                    };
                }
            }
            catch
            {
                // Si hay un error general, no modificar la operación
                // Esto permite que Swagger continúe generando el resto de la documentación
            }
        }

        private bool IsFormFileType(Type type, Type formFileType)
        {
            if (type == formFileType)
                return true;
            
            if (type.IsGenericType && 
                type.GetGenericTypeDefinition() == typeof(Nullable<>) &&
                type.GetGenericArguments()[0] == formFileType)
                return true;
            
            return false;
        }

        private void AddModelProperties(Type modelType, Dictionary<string, OpenApiSchema> properties, OperationFilterContext context)
        {
            try
            {
                var typeProperties = modelType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (var prop in typeProperties)
                {
                    var propName = prop.Name;
                    if (properties.ContainsKey(propName))
                        continue;

                    var propType = prop.PropertyType;
                    var schema = GetSchemaForType(propType, context);
                    properties[propName] = schema;
                }
            }
            catch
            {
                // Ignorar errores al procesar propiedades
            }
        }

        private OpenApiSchema GetSchemaForType(Type type, OperationFilterContext context)
        {
            try
            {
                // Manejar tipos nullable
                var underlyingType = Nullable.GetUnderlyingType(type) ?? type;

                if (underlyingType == typeof(string))
                {
                    return new OpenApiSchema { Type = "string" };
                }
                else if (underlyingType == typeof(int))
                {
                    return new OpenApiSchema { Type = "integer", Format = "int32" };
                }
                else if (underlyingType == typeof(bool))
                {
                    return new OpenApiSchema { Type = "boolean" };
                }
                else if (underlyingType == typeof(DateTime))
                {
                    return new OpenApiSchema { Type = "string", Format = "date-time" };
                }
                else if (underlyingType == typeof(DateTime?))
                {
                    return new OpenApiSchema { Type = "string", Format = "date-time", Nullable = true };
                }
                else
                {
                    // Para otros tipos, usar string como fallback
                    return new OpenApiSchema { Type = "string" };
                }
            }
            catch
            {
                return new OpenApiSchema { Type = "string" };
            }
        }
    }
}

