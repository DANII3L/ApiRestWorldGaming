using FluentValidation.Results;
using ApiRestWorldGaming.Models;

namespace ApiRestWorldGaming.Validators
{
    /// <summary>
    /// Servicio de validación que maneja las validaciones para diferentes entidades usando validadores estáticos
    /// </summary>
    public class ValidatorService : IValidatorService
    {
        /// <summary>
        /// Valida un objeto para operación de creación
        /// </summary>
        /// <typeparam name="T">Tipo de objeto a validar</typeparam>
        /// <param name="obj">Objeto a validar</param>
        /// <returns>Resultado de la validación</returns>
        public ValidationResult ValidateForCreate<T>(T obj)
        {
            return obj switch
            {
                Torneos torneo => StaticTorneosValidator.ValidateForCreate(torneo),
                _ => throw new NotSupportedException($"No hay validador disponible para el tipo {typeof(T).Name}")
            };
        }

        /// <summary>
        /// Valida un objeto para operación de actualización
        /// </summary>
        /// <typeparam name="T">Tipo de objeto a validar</typeparam>
        /// <param name="obj">Objeto a validar</param>
        /// <returns>Resultado de la validación</returns>
        public ValidationResult ValidateForUpdate<T>(T obj)
        {
            return obj switch
            {
                Torneos torneo => StaticTorneosValidator.ValidateForUpdate(torneo),
                _ => throw new NotSupportedException($"No hay validador disponible para el tipo {typeof(T).Name}")
            };
        }

        /// <summary>
        /// Verifica si la validación fue exitosa
        /// </summary>
        /// <param name="result">Resultado de la validación</param>
        /// <returns>True si la validación fue exitosa</returns>
        public bool IsValid(ValidationResult result)
        {
            return result.IsValid;
        }

        /// <summary>
        /// Obtiene los errores de validación como una lista de strings
        /// </summary>
        /// <param name="result">Resultado de la validación</param>
        /// <returns>Lista de errores</returns>
        public List<string> GetErrors(ValidationResult result)
        {
            return result.Errors.Select(e => e.ErrorMessage).ToList();
        }
    }
}
