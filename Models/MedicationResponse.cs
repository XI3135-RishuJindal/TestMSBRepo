namespace MedicationService.Models
{
    /// <summary>
    /// Represents a successful response from the medication service
    /// </summary>
    public class MedicationResponse
    {
        /// <summary>
        /// Indicates whether the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// A message describing the result of the operation
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// A unique identifier for the submitted medication record
        /// </summary>
        public string MedicationId { get; set; } = string.Empty;

        /// <summary>
        /// The timestamp when the medication was processed
        /// </summary>
        public DateTime ProcessedAt { get; set; }
    }
}