using ApiRestWorldGaming.Models;
using FluentValidation;
using FluentValidation.Results;

namespace ApiRestWorldGaming.Validators
{
    /// <summary>
    /// Validador estático para la entidad EstadisticasEquipo que diferencia entre operaciones de creación y actualización
    /// </summary>
    public static class StaticEstadisticasEquipoValidator
    {
        /// <summary>
        /// Valida estadísticas de equipo para operación de creación
        /// </summary>
        /// <param name="estadisticas">Estadísticas a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForCreate(EstadisticasEquipo estadisticas)
        {
            return StaticValidator.ValidateForCreate(estadisticas, ConfigureCreateRules);
        }

        /// <summary>
        /// Valida estadísticas de equipo para operación de actualización
        /// </summary>
        /// <param name="estadisticas">Estadísticas a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForUpdate(EstadisticasEquipo estadisticas)
        {
            return StaticValidator.ValidateForUpdate(estadisticas, ConfigureUpdateRules);
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de creación
        /// En creación, todos los campos requeridos deben estar presentes
        /// </summary>
        private static void ConfigureCreateRules(AbstractValidator<EstadisticasEquipo> validator)
        {
            validator.RuleFor(x => x.EquipoId)
                .GreaterThan(0).WithMessage("El ID del equipo es obligatorio y debe ser mayor a 0");

            validator.RuleFor(x => x.TotalMatches)
                .GreaterThanOrEqualTo(0).WithMessage("El número total de partidas no puede ser negativo");

            validator.RuleFor(x => x.Wins)
                .GreaterThanOrEqualTo(0).WithMessage("El número de victorias no puede ser negativo");

            validator.RuleFor(x => x.Losses)
                .GreaterThanOrEqualTo(0).WithMessage("El número de derrotas no puede ser negativo");

            validator.RuleFor(x => x.Rank)
                .MaximumLength(50).WithMessage("El rank no puede exceder 50 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Rank));

            validator.RuleFor(x => x.Tier)
                .NotEmpty().WithMessage("El tier es obligatorio")
                .MaximumLength(20).WithMessage("El tier no puede exceder 20 caracteres")
                .Must(BeValidTier).WithMessage("El tier debe ser uno de los valores válidos: bronze, silver, gold, platinum, diamond, master, grandmaster");

            validator.RuleFor(x => x.Points)
                .GreaterThanOrEqualTo(0).WithMessage("Los puntos no pueden ser negativos");

            // Validar consistencia de datos
            validator.RuleFor(x => x)
                .Must(x => x.Wins + x.Losses <= x.TotalMatches)
                .WithMessage("La suma de victorias y derrotas no puede exceder el total de partidas");
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de actualización
        /// En actualización, solo el ID es obligatorio, los demás campos son opcionales
        /// </summary>
        private static void ConfigureUpdateRules(AbstractValidator<EstadisticasEquipo> validator)
        {
            // En actualización, solo el ID es obligatorio
            validator.RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("El ID de las estadísticas es obligatorio para actualización");

            // Los demás campos son opcionales pero si se proporcionan, deben cumplir las validaciones
            validator.RuleFor(x => x.EquipoId)
                .GreaterThan(0).WithMessage("El ID del equipo debe ser mayor a 0")
                .When(x => x.EquipoId > 0);

            validator.RuleFor(x => x.TotalMatches)
                .GreaterThanOrEqualTo(0).WithMessage("El número total de partidas no puede ser negativo")
                .When(x => x.TotalMatches >= 0);

            validator.RuleFor(x => x.Wins)
                .GreaterThanOrEqualTo(0).WithMessage("El número de victorias no puede ser negativo")
                .When(x => x.Wins >= 0);

            validator.RuleFor(x => x.Losses)
                .GreaterThanOrEqualTo(0).WithMessage("El número de derrotas no puede ser negativo")
                .When(x => x.Losses >= 0);

            validator.RuleFor(x => x.Rank)
                .MaximumLength(50).WithMessage("El rank no puede exceder 50 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Rank));

            validator.RuleFor(x => x.Tier)
                .NotEmpty().WithMessage("El tier no puede estar vacío")
                .MaximumLength(20).WithMessage("El tier no puede exceder 20 caracteres")
                .Must(BeValidTier).WithMessage("El tier debe ser uno de los valores válidos: bronze, silver, gold, platinum, diamond, master, grandmaster")
                .When(x => !string.IsNullOrEmpty(x.Tier));

            validator.RuleFor(x => x.Points)
                .GreaterThanOrEqualTo(0).WithMessage("Los puntos no pueden ser negativos")
                .When(x => x.Points >= 0);

            // Validar consistencia de datos
            validator.RuleFor(x => x)
                .Must(x => x.Wins + x.Losses <= x.TotalMatches)
                .WithMessage("La suma de victorias y derrotas no puede exceder el total de partidas")
                .When(x => x.Wins >= 0 && x.Losses >= 0 && x.TotalMatches >= 0);
        }

        /// <summary>
        /// Valida que el tier sea uno de los valores permitidos
        /// </summary>
        /// <param name="tier">Tier a validar</param>
        /// <returns>True si es válido</returns>
        private static bool BeValidTier(string tier)
        {
            var tiersValidos = new[] { "bronze", "silver", "gold", "platinum", "diamond", "master", "grandmaster" };
            return tiersValidos.Contains(tier.ToLower());
        }
    }
}









