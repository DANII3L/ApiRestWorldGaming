using FluentValidation.Results;

namespace ApiRestWorldGaming.Validators
{
    /// <summary>
    /// Interfaz para el servicio de validación
    /// </summary>
    public interface IValidatorService
    {
        /// <summary>
        /// Valida un objeto para operación de creación
        /// </summary>
        /// <typeparam name="T">Tipo de objeto a validar</typeparam>
        /// <param name="obj">Objeto a validar</param>
        /// <returns>Resultado de la validación</returns>
        ValidationResult ValidateForCreate<T>(T obj);

        /// <summary>
        /// Valida un objeto para operación de actualización
        /// </summary>
        /// <typeparam name="T">Tipo de objeto a validar</typeparam>
        /// <param name="obj">Objeto a validar</param>
        /// <returns>Resultado de la validación</returns>
        ValidationResult ValidateForUpdate<T>(T obj);

        /// <summary>
        /// Verifica si la validación fue exitosa
        /// </summary>
        /// <param name="result">Resultado de la validación</param>
        /// <returns>True si la validación fue exitosa</returns>
        bool IsValid(ValidationResult result);

        /// <summary>
        /// Obtiene los errores de validación como una lista de strings
        /// </summary>
        /// <param name="result">Resultado de la validación</param>
        /// <returns>Lista de errores</returns>
        List<string> GetErrors(ValidationResult result);
    }
}
