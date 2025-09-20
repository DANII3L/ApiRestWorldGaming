using System.Reflection;
using System.Reflection.Emit;
using System.Text.Json;

namespace ApiRestWorldGaming.Services
{
    /// <summary>
    /// Servicio para crear objetos dinámicos a partir de diccionarios
    /// </summary>
    public class DynamicObjectCreatorService
    {
        private readonly JsonConverterService _jsonConverter;

        public DynamicObjectCreatorService(JsonConverterService jsonConverter)
        {
            _jsonConverter = jsonConverter;
        }

        /// <summary>
        /// Crea un objeto anónimo dinámico a partir de un diccionario
        /// </summary>
        public object CreateAnonymousObject(Dictionary<string, object> dict)
        {
            if (dict.Count == 0)
                return new object();

            var properties = ProcessProperties(dict);
            return CreateDynamicAnonymousObject(properties);
        }

        private Dictionary<string, object> ProcessProperties(Dictionary<string, object> dict)
        {
            var properties = new Dictionary<string, object>();
            
            foreach (var kvp in dict)
            {
                var value = kvp.Value is JsonElement jsonElement 
                    ? _jsonConverter.ConvertJsonElementToObject(jsonElement)
                    : kvp.Value;
                properties[kvp.Key] = value;
            }

            return properties;
        }

        private object CreateDynamicAnonymousObject(Dictionary<string, object> properties)
        {
            try
            {
                var typeBuilder = CreateAnonymousType(properties);
                var instance = Activator.CreateInstance(typeBuilder);
                
                SetPropertyValues(instance, typeBuilder, properties);
                return instance!;
            }
            catch (Exception)
            {
                // Fallback: retornar el diccionario si falla la creación dinámica
                return properties;
            }
        }

        private void SetPropertyValues(object instance, Type typeBuilder, Dictionary<string, object> properties)
        {
            foreach (var kvp in properties)
            {
                var property = typeBuilder.GetProperty(kvp.Key);
                if (property?.CanWrite == true)
                {
                    var convertedValue = _jsonConverter.ConvertValueToPropertyType(kvp.Value, property.PropertyType);
                    property.SetValue(instance, convertedValue);
                }
            }
        }

        private Type CreateAnonymousType(Dictionary<string, object> properties)
        {
            var assemblyName = new AssemblyName("DynamicAnonymousTypes");
            var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
            var moduleBuilder = assemblyBuilder.DefineDynamicModule("DynamicModule");
            var typeBuilder = moduleBuilder.DefineType("AnonymousType", TypeAttributes.Public);
            
            foreach (var kvp in properties)
            {
                CreateProperty(typeBuilder, kvp.Key, kvp.Value);
            }
            
            return typeBuilder.CreateType()!;
        }

        private void CreateProperty(TypeBuilder typeBuilder, string propertyName, object value)
        {
            var propertyType = _jsonConverter.GetPropertyType(value);
            var fieldBuilder = typeBuilder.DefineField($"_{propertyName}", propertyType, FieldAttributes.Private);
            var propertyBuilder = typeBuilder.DefineProperty(propertyName, PropertyAttributes.HasDefault, propertyType, null);
            
            // Crear getter
            var getterBuilder = CreateGetter(typeBuilder, propertyName, propertyType, fieldBuilder);
            
            // Crear setter
            var setterBuilder = CreateSetter(typeBuilder, propertyName, propertyType, fieldBuilder);
            
            propertyBuilder.SetGetMethod(getterBuilder);
            propertyBuilder.SetSetMethod(setterBuilder);
        }

        private MethodBuilder CreateGetter(TypeBuilder typeBuilder, string propertyName, Type propertyType, FieldBuilder fieldBuilder)
        {
            var getterBuilder = typeBuilder.DefineMethod($"get_{propertyName}", 
                MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig, 
                propertyType, Type.EmptyTypes);
            
            var getterIL = getterBuilder.GetILGenerator();
            getterIL.Emit(OpCodes.Ldarg_0);
            getterIL.Emit(OpCodes.Ldfld, fieldBuilder);
            getterIL.Emit(OpCodes.Ret);
            
            return getterBuilder;
        }

        private MethodBuilder CreateSetter(TypeBuilder typeBuilder, string propertyName, Type propertyType, FieldBuilder fieldBuilder)
        {
            var setterBuilder = typeBuilder.DefineMethod($"set_{propertyName}", 
                MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig, 
                null, new[] { propertyType });
            
            var setterIL = setterBuilder.GetILGenerator();
            setterIL.Emit(OpCodes.Ldarg_0);
            setterIL.Emit(OpCodes.Ldarg_1);
            setterIL.Emit(OpCodes.Stfld, fieldBuilder);
            setterIL.Emit(OpCodes.Ret);
            
            return setterBuilder;
        }
    }
}
