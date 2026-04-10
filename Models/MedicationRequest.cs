namespace MedicationService.Models
{
    /// <summary>
    /// Represents a medication data submission request
    /// </summary>
    public class MedicationRequest
    {
        /// <summary>
        /// The name of the medication
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The dosage of the medication (e.g., "10mg", "500ml")
        /// </summary>
        public string Dosage { get; set; } = string.Empty;

        /// <summary>
        /// The frequency of administration (e.g., "twice daily", "as needed")
        /// </summary>
        public string Frequency { get; set; } = string.Empty;

        /// <summary>
        /// The route of administration (e.g., "oral", "injection", "topical")
        /// </summary>
        public string Route { get; set; } = string.Empty;

        /// <summary>
        /// Optional notes or instructions for the medication
        /// </summary>
        public string? Notes { get; set; }

        /// <summary>
        /// The date when the medication was prescribed
        /// </summary>
        public DateTime PrescribedDate { get; set; }

        /// <summary>
        /// The prescribing physician or healthcare provider
        /// </summary>
        public string PrescribedBy { get; set; } = string.Empty;
    }
}