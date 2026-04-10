using System.ComponentModel.DataAnnotations;

namespace MedicationService.Models
{
    /// <summary>
    /// Represents medication data submitted to the service.
    /// Organization: 95bd4e80-e002-4fe5-ab71-fa85aad9fec8
    /// Project: c146ce5e-9e07-49d9-8d30-a184f2c17e32
    /// Service ID: SVC-01
    /// Service Name: Medication Service
    /// </summary>
    public class Medication
    {
        /// <summary>
        /// Unique identifier for the medication.
        /// </summary>
        [Required(ErrorMessage = "MedicationId is required.")]
        public string MedicationId { get; set; } = string.Empty;

        /// <summary>
        /// Name of the medication.
        /// </summary>
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 200 characters.")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Dosage information for the medication.
        /// </summary>
        [Required(ErrorMessage = "Dosage is required.")]
        public string Dosage { get; set; } = string.Empty;

        /// <summary>
        /// Frequency of medication administration.
        /// </summary>
        public string? Frequency { get; set; }

        /// <summary>
        /// Additional notes or instructions.
        /// </summary>
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Response model for medication submission.
    /// </summary>
    public class MedicationResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? MedicationId { get; set; }
        public List<string>? Errors { get; set; }
    }
}
