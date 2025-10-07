using FluentValidation;
using FluentValidation.Results;

namespace ApiRestWorldGaming.Validators
{
    /// <summary>
    /// Clase estática base para validadores que diferencia entre operaciones de creación y actualización
    /// </summary>
    public static class StaticValidator
    {
        /// <summary>
        /// Valida un objeto para operación de creación
        /// </summary>
        /// <typeparam name="T">Tipo de objeto a validar</typeparam>
        /// <param name="obj">Objeto a validar</param>
        /// <param name="createRules">Reglas de validación para creación</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForCreate<T>(T obj, Action<AbstractValidator<T>> createRules)
        {
            var validator = new InlineValidator<T>();
            createRules(validator);
            return validator.Validate(obj);
        }

        /// <summary>
        /// Valida un objeto para operación de actualización
        /// </summary>
        /// <typeparam name="T">Tipo de objeto a validar</typeparam>
        /// <param name="obj">Objeto a validar</param>
        /// <param name="updateRules">Reglas de validación para actualización</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForUpdate<T>(T obj, Action<AbstractValidator<T>> updateRules)
        {
            var validator = new InlineValidator<T>();
            updateRules(validator);
            return validator.Validate(obj);
        }

        /// <summary>
        /// Verifica si la validación fue exitosa
        /// </summary>
        /// <param name="result">Resultado de la validación</param>
        /// <returns>True si la validación fue exitosa</returns>
        public static bool IsValid(ValidationResult result)
        {
            return result.IsValid;
        }

        /// <summary>
        /// Obtiene los errores de validación como una lista de strings
        /// </summary>
        /// <param name="result">Resultado de la validación</param>
        /// <returns>Lista de errores</returns>
        public static List<string> GetErrors(ValidationResult result)
        {
            return result.Errors.Select(e => e.ErrorMessage).ToList();
        }
    }
}
