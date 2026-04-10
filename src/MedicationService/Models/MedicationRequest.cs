using System.ComponentModel.DataAnnotations;

namespace MedicationService.Models;

/// <summary>
/// Represents a medication data submission request.
/// </summary>
public class MedicationRequest
{
    /// <summary>
    /// Unique identifier for the medication.
    /// </summary>
    public string? MedicationId { get; set; }

    /// <summary>
    /// Name of the medication.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Dosage of the medication (e.g., "500mg").
    /// </summary>
    public string? Dosage { get; set; }

    /// <summary>
    /// Frequency of medication intake (e.g., "twice daily").
    /// </summary>
    public string? Frequency { get; set; }

    /// <summary>
    /// Patient identifier associated with this medication.
    /// </summary>
    public string? PatientId { get; set; }

    /// <summary>
    /// Prescribing physician identifier.
    /// </summary>
    public string? PrescriberId { get; set; }

    /// <summary>
    /// Date when the prescription was issued.
    /// </summary>
    public DateTime? PrescriptionDate { get; set; }

    /// <summary>
    /// Date when the prescription expires.
    /// </summary>
    public DateTime? ExpirationDate { get; set; }

    /// <summary>
    /// Additional notes or instructions.
    /// </summary>
    public string? Notes { get; set; }
}
