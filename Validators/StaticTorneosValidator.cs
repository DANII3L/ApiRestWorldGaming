using ApiRestWorldGaming.Models;
using FluentValidation;
using FluentValidation.Results;

namespace ApiRestWorldGaming.Validators
{
    /// <summary>
    /// Validador estático para la entidad Torneos que diferencia entre operaciones de creación y actualización
    /// </summary>
    public static class StaticTorneosValidator
    {
        /// <summary>
        /// Valida un torneo para operación de creación
        /// </summary>
        /// <param name="torneo">Torneo a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForCreate(Torneos torneo)
        {
            return StaticValidator.ValidateForCreate(torneo, ConfigureCreateRules);
        }

        /// <summary>
        /// Valida un torneo para operación de actualización
        /// </summary>
        /// <param name="torneo">Torneo a validar</param>
        /// <returns>Resultado de la validación</returns>
        public static ValidationResult ValidateForUpdate(Torneos torneo)
        {
            return StaticValidator.ValidateForUpdate(torneo, ConfigureUpdateRules);
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de creación
        /// En creación, todos los campos requeridos deben estar presentes
        /// </summary>
        private static void ConfigureCreateRules(AbstractValidator<Torneos> validator)
        {
            validator.RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("El nombre del torneo es obligatorio")
                .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres");

            validator.RuleFor(x => x.JuegoId)
                .GreaterThan(0).WithMessage("El ID del juego es obligatorio y debe ser mayor a 0");

            validator.RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Descripcion));

            validator.RuleFor(x => x.FechaInicio)
                .NotEmpty().WithMessage("La fecha de inicio es obligatoria")
                .GreaterThan(DateTime.MinValue).WithMessage("La fecha de inicio debe ser válida")
                .When(x => x.FechaInicio != DateTime.MinValue);

            validator.RuleFor(x => x.FechaFin)
                .NotEmpty().WithMessage("La fecha de fin es obligatoria")
                .GreaterThan(DateTime.MinValue).WithMessage("La fecha de fin debe ser válida")
                .Must((model, fechaFin) => 
                {
                    // Normalizar fechas a UTC para comparación consistente
                    var fechaInicioUtc = model.FechaInicio.Kind == DateTimeKind.Local ? 
                        model.FechaInicio.ToUniversalTime() : model.FechaInicio;
                    var fechaFinUtc = fechaFin.Kind == DateTimeKind.Local ? 
                        fechaFin.ToUniversalTime() : fechaFin;
                    
                    return fechaFinUtc > fechaInicioUtc;
                })
                .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio");

            validator.RuleFor(x => x.MaxParticipantes)
                .GreaterThan(0).WithMessage("El número máximo de participantes debe ser mayor a 0");

            validator.RuleFor(x => x.MaxJugadores)
                .GreaterThan(0).WithMessage("El número máximo de jugadores debe ser mayor a 0");

            validator.RuleFor(x => x.Titulares)
                .GreaterThan(0).WithMessage("El número de titulares debe ser mayor a 0");

            validator.RuleFor(x => x.Suplentes)
                .GreaterThanOrEqualTo(0).WithMessage("El número de suplentes no puede ser negativo");

            validator.RuleFor(x => x.Premio)
                .MaximumLength(100).WithMessage("El premio no puede exceder 100 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Premio));

            validator.RuleFor(x => x.Estado)
                .MaximumLength(20).WithMessage("El estado no puede exceder 20 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Estado));

            validator.RuleFor(x => x.CostoEntrada)
                .GreaterThanOrEqualTo(0).WithMessage("El costo de entrada no puede ser negativo");

            validator.RuleFor(x => x.Imagen)
                .MaximumLength(500).WithMessage("La URL de la imagen no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Imagen));

            validator.RuleFor(x => x.CantidadEquipos)
                .GreaterThan(0).WithMessage("El número de equipos debe ser mayor a 0");

            validator.RuleFor(x => x.Dificultad)
                .NotEmpty().WithMessage("La dificultad es obligatoria")
                .MaximumLength(50).WithMessage("La dificultad no puede exceder 50 caracteres");
        }

        /// <summary>
        /// Configura las reglas de validación para operaciones de actualización
        /// En actualización, solo el ID es obligatorio, los demás campos son opcionales
        /// </summary>
        private static void ConfigureUpdateRules(AbstractValidator<Torneos> validator)
        {
            // En actualización, solo el ID es obligatorio
            validator.RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("El ID del torneo es obligatorio para actualización");

            // Los demás campos son opcionales pero si se proporcionan, deben cumplir las validaciones
            validator.RuleFor(x => x.Nombre)
                .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Nombre));

            validator.RuleFor(x => x.JuegoId)
                .GreaterThan(0).WithMessage("El ID del juego debe ser mayor a 0")
                .When(x => x.JuegoId > 0);

            validator.RuleFor(x => x.Descripcion)
                .MaximumLength(500).WithMessage("La descripción no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Descripcion));

            validator.RuleFor(x => x.FechaInicio)
                .GreaterThan(DateTime.MinValue).WithMessage("La fecha de inicio debe ser válida")
                .When(x => x.FechaInicio != DateTime.MinValue);

            validator.RuleFor(x => x.FechaFin)
                .GreaterThan(DateTime.MinValue).WithMessage("La fecha de fin debe ser válida")
                .Must((model, fechaFin) => 
                {
                    // Normalizar fechas a UTC para comparación consistente
                    var fechaInicioUtc = model.FechaInicio.Kind == DateTimeKind.Local ? 
                        model.FechaInicio.ToUniversalTime() : model.FechaInicio;
                    var fechaFinUtc = fechaFin.Kind == DateTimeKind.Local ? 
                        fechaFin.ToUniversalTime() : fechaFin;
                    
                    return fechaFinUtc > fechaInicioUtc;
                })
                .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio")
                .When(x => x.FechaFin != DateTime.MinValue && x.FechaInicio != DateTime.MinValue);

            validator.RuleFor(x => x.MaxParticipantes)
                .GreaterThan(0).WithMessage("El número máximo de participantes debe ser mayor a 0")
                .When(x => x.MaxParticipantes > 0);

            validator.RuleFor(x => x.MaxJugadores)
                .GreaterThan(0).WithMessage("El número máximo de jugadores debe ser mayor a 0")
                .When(x => x.MaxJugadores > 0);

            validator.RuleFor(x => x.Titulares)
                .GreaterThan(0).WithMessage("El número de titulares debe ser mayor a 0")
                .When(x => x.Titulares > 0);

            validator.RuleFor(x => x.Suplentes)
                .GreaterThanOrEqualTo(0).WithMessage("El número de suplentes no puede ser negativo")
                .When(x => x.Suplentes >= 0);

            validator.RuleFor(x => x.Premio)
                .MaximumLength(100).WithMessage("El premio no puede exceder 100 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Premio));

            validator.RuleFor(x => x.Estado)
                .MaximumLength(20).WithMessage("El estado no puede exceder 20 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Estado));

            validator.RuleFor(x => x.CostoEntrada)
                .GreaterThanOrEqualTo(0).WithMessage("El costo de entrada no puede ser negativo")
                .When(x => x.CostoEntrada >= 0);

            validator.RuleFor(x => x.Imagen)
                .MaximumLength(500).WithMessage("La URL de la imagen no puede exceder 500 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Imagen));

            validator.RuleFor(x => x.CantidadEquipos)
                .GreaterThan(0).WithMessage("El número de equipos debe ser mayor a 0")
                .When(x => x.CantidadEquipos > 0);

            validator.RuleFor(x => x.Dificultad)
                .MaximumLength(50).WithMessage("La dificultad no puede exceder 50 caracteres")
                .When(x => !string.IsNullOrEmpty(x.Dificultad));
        }
    }
}
