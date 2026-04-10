using FluentValidation;
using MedicationService.Models;

namespace MedicationService.Validators
{
    /// <summary>
    /// Validator for MedicationRequest objects
    /// </summary>
    public class MedicationRequestValidator : AbstractValidator<MedicationRequest>
    {
        public MedicationRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Medication name is required")
                .MaximumLength(200)
                .WithMessage("Medication name cannot exceed 200 characters");

            RuleFor(x => x.Dosage)
                .NotEmpty()
                .WithMessage("Dosage is required")
                .MaximumLength(50)
                .WithMessage("Dosage cannot exceed 50 characters")
                .Matches(@"^[\d\.]+(mg|ml|g|mcg|units?|tablets?|capsules?|drops?|sprays?|puffs?)\s*(per\s+(day|dose|kg|lb))?$")
                .WithMessage("Dosage must be in a valid format (e.g., '10mg', '500ml', '2 tablets per day')");

            RuleFor(x => x.Frequency)
                .NotEmpty()
                .WithMessage("Frequency is required")
                .MaximumLength(100)
                .WithMessage("Frequency cannot exceed 100 characters");

            RuleFor(x => x.Route)
                .NotEmpty()
                .WithMessage("Route of administration is required")
                .MaximumLength(50)
                .WithMessage("Route cannot exceed 50 characters")
                .Must(BeValidRoute)
                .WithMessage("Route must be one of: oral, injection, topical, inhalation, sublingual, rectal, transdermal");

            RuleFor(x => x.PrescribedDate)
                .NotEmpty()
                .WithMessage("Prescribed date is required")
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("Prescribed date cannot be in the future");

            RuleFor(x => x.PrescribedBy)
                .NotEmpty()
                .WithMessage("Prescribing physician is required")
                .MaximumLength(100)
                .WithMessage("Prescribing physician name cannot exceed 100 characters");

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes cannot exceed 500 characters")
                .When(x => !string.IsNullOrEmpty(x.Notes));
        }

        private bool BeValidRoute(string route)
        {
            var validRoutes = new[] { "oral", "injection", "topical", "inhalation", "sublingual", "rectal", "transdermal" };
            return validRoutes.Contains(route.ToLowerInvariant());
        }
    }
}