using FluentValidation;
using MedicationService.Models;

namespace MedicationService.Validators;

/// <summary>
/// Validator for MedicationRequest using FluentValidation.
/// </summary>
public class MedicationRequestValidator : AbstractValidator<MedicationRequest>
{
    public MedicationRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Medication name is required.")
            .MaximumLength(200)
            .WithMessage("Medication name must not exceed 200 characters.");

        RuleFor(x => x.Dosage)
            .NotEmpty()
            .WithMessage("Dosage is required.")
            .MaximumLength(50)
            .WithMessage("Dosage must not exceed 50 characters.");

        RuleFor(x => x.Frequency)
            .NotEmpty()
            .WithMessage("Frequency is required.")
            .MaximumLength(100)
            .WithMessage("Frequency must not exceed 100 characters.");

        RuleFor(x => x.PatientId)
            .NotEmpty()
            .WithMessage("Patient ID is required.")
            .MaximumLength(50)
            .WithMessage("Patient ID must not exceed 50 characters.");

        RuleFor(x => x.PrescriberId)
            .NotEmpty()
            .WithMessage("Prescriber ID is required.")
            .MaximumLength(50)
            .WithMessage("Prescriber ID must not exceed 50 characters.");

        RuleFor(x => x.PrescriptionDate)
            .NotNull()
            .WithMessage("Prescription date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
            .WithMessage("Prescription date cannot be in the future.");

        RuleFor(x => x.ExpirationDate)
            .GreaterThan(x => x.PrescriptionDate)
            .When(x => x.ExpirationDate.HasValue && x.PrescriptionDate.HasValue)
            .WithMessage("Expiration date must be after prescription date.");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Notes must not exceed 1000 characters.");
    }
}
