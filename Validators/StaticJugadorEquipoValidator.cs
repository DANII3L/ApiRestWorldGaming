using ApiRestWorldGaming.Models;
using FluentValidation;
using FluentValidation.Results;

namespace ApiRestWorldGaming.Validators
{
    /// <summary>
    /// Validador estático para la entidad JugadorEquipo que diferencia entre operaciones de creación y actualización
    /// </summary>
    public static class StaticJugadorEquipoValidator
    {
        /// <summary>
        /// Valida una relación jugador-equipo para operación de creación
        /// </summary>
        /// <param name="jugadorEquipo">Relación jugador-equipo a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForCreate(JugadorEquipo jugadorEquipo)
        {
            return StaticValidator.ValidateForCreate(jugadorEquipo, ConfigureCreateRules);
        }

        /// <summary>
        /// Valida una relación jugador-equipo para operación de actualización
        /// </summary>
        /// <param name="jugadorEquipo">Relación jugador-equipo a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForUpdate(JugadorEquipo jugadorEquipo)
        {
            return StaticValidator.ValidateForUpdate(jugadorEquipo, ConfigureUpdateRules);
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de creación
        /// En creación, todos los campos requeridos deben estar presentes
        /// </summary>
        private static void ConfigureCreateRules(AbstractValidator<JugadorEquipo> validator)
        {
            validator.RuleFor(x => x.UsuarioId)
                .GreaterThan(0).WithMessage("El ID del usuario es obligatorio y debe ser mayor a 0");

            validator.RuleFor(x => x.EquipoId)
                .GreaterThan(0).WithMessage("El ID del equipo es obligatorio y debe ser mayor a 0");

            // Validar que no se pueda crear una relación duplicada
            // Esta validación se manejará a nivel de base de datos con la restricción UNIQUE
            // pero podemos agregar una validación adicional aquí si es necesario

            validator.RuleFor(x => x.FechaUnion)
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("La fecha de unión no puede ser futura")
                .When(x => x.FechaUnion.HasValue);
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de actualización
        /// En actualización, solo el ID es obligatorio, los demás campos son opcionales
        /// </summary>
        private static void ConfigureUpdateRules(AbstractValidator<JugadorEquipo> validator)
        {
            // En actualización, solo el ID es obligatorio
            validator.RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("El ID de la relación jugador-equipo es obligatorio para actualización");

            // Los demás campos son opcionales pero si se proporcionan, deben cumplir las validaciones
            validator.RuleFor(x => x.UsuarioId)
                .GreaterThan(0).WithMessage("El ID del usuario debe ser mayor a 0")
                .When(x => x.UsuarioId > 0);

            validator.RuleFor(x => x.EquipoId)
                .GreaterThan(0).WithMessage("El ID del equipo debe ser mayor a 0")
                .When(x => x.EquipoId > 0);

            validator.RuleFor(x => x.FechaUnion)
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("La fecha de unión no puede ser futura")
                .When(x => x.FechaUnion.HasValue);
        }
    }
}

