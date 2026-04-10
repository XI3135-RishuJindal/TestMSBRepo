namespace MedicationService.Models
{
    /// <summary>
    /// Represents an error response from the medication service
    /// </summary>
    public class ErrorResponse
    {
        /// <summary>
        /// Indicates that the operation failed
        /// </summary>
        public bool Success { get; set; } = false;

        /// <summary>
        /// A general error message
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Detailed validation errors, if any
        /// </summary>
        public List<ValidationError> Errors { get; set; } = new List<ValidationError>();

        /// <summary>
        /// The timestamp when the error occurred
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Represents a specific validation error
    /// </summary>
    public class ValidationError
    {
        /// <summary>
        /// The field or property that failed validation
        /// </summary>
        public string Field { get; set; } = string.Empty;

        /// <summary>
        /// The validation error message
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}