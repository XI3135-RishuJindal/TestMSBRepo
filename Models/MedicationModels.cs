using System.ComponentModel.DataAnnotations;

namespace MedicationService
{
    /// <summary>
    /// Request model for medication submission
    /// </summary>
    public class MedicationRequest
    {
        [Required(ErrorMessage = "Patient ID is required")]
        public string PatientId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Medication name is required")]
        [StringLength(200, ErrorMessage = "Medication name cannot exceed 200 characters")]
        public string MedicationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Dosage is required")]
        [StringLength(100, ErrorMessage = "Dosage cannot exceed 100 characters")]
        public string Dosage { get; set; } = string.Empty;

        [Required(ErrorMessage = "Frequency is required")]
        [StringLength(100, ErrorMessage = "Frequency cannot exceed 100 characters")]
        public string Frequency { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Instructions cannot exceed 500 characters")]
        public string? Instructions { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [StringLength(100, ErrorMessage = "Prescribing doctor cannot exceed 100 characters")]
        public string? PrescribingDoctor { get; set; }
    }

    /// <summary>
    /// Response model for medication submission
    /// </summary>
    public class MedicationResponse
    {
        public Guid Id { get; set; }
        public string PatientId { get; set; } = string.Empty;
        public string MedicationName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string? Instructions { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? PrescribingDoctor { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}