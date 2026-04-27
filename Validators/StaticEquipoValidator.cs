using ApiRestWorldGaming.Models;
using FluentValidation;
using FluentValidation.Results;

namespace ApiRestWorldGaming.Validators
{
    /// <summary>
    /// Validador estático para la entidad Equipo que diferencia entre operaciones de creación y actualización
    /// </summary>
    public static class StaticEquipoValidator
    {
        /// <summary>
        /// Valida un equipo para operación de creación
        /// </summary>
        /// <param name="equipo">Equipo a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForCreate(Equipo equipo)
        {
            return StaticValidator.ValidateForCreate(equipo, ConfigureCreateRules);
        }

        /// <summary>
        /// Valida un equipo para operación de actualización
        /// </summary>
        /// <param name="equipo">Equipo a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForUpdate(Equipo equipo)
        {
            return StaticValidator.ValidateForUpdate(equipo, ConfigureUpdateRules);
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de creación
        /// En creación, todos los campos requeridos deben estar presentes
        /// </summary>
        private static void ConfigureCreateRules(AbstractValidator<Equipo> validator)
        {
            validator.RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del equipo es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

            validator.RuleFor(x => x.CreadorId)
                .GreaterThan(0).WithMessage("El ID del creador es obligatorio y debe ser mayor a 0");

            validator.RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Descripcion));

            validator.RuleFor(x => x.Logo)
                .MaximumLength(500).WithMessage("La URL del logo no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Logo));

            validator.RuleFor(x => x.Imagen)
                .MaximumLength(500).WithMessage("La URL de la imagen no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Imagen));

            validator.RuleFor(x => x.Tag)
                .MaximumLength(10).WithMessage("El tag no puede exceder 10 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Tag));
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de actualización
        /// En actualización, solo el ID es obligatorio, los demás campos son opcionales
        /// </summary>
        private static void ConfigureUpdateRules(AbstractValidator<Equipo> validator)
        {
            // En actualización, solo el ID es obligatorio
            validator.RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("El ID del equipo es obligatorio para actualización");

            // Los demás campos son opcionales pero si se proporcionan, deben cumplir las validaciones
            validator.RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del equipo no puede estar vacío")
                .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Nombre));

            validator.RuleFor(x => x.CreadorId)
                .GreaterThan(0).WithMessage("El ID del creador debe ser mayor a 0")
                .When(x => x.CreadorId > 0);

            validator.RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Descripcion));

            validator.RuleFor(x => x.Logo)
                .MaximumLength(500).WithMessage("La URL del logo no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Logo));

            validator.RuleFor(x => x.Imagen)
                .MaximumLength(500).WithMessage("La URL de la imagen no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Imagen));

            validator.RuleFor(x => x.Tag)
                .MaximumLength(10).WithMessage("El tag no puede exceder 10 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Tag));
        }
    }
}
