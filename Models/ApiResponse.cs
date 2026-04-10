namespace MedicationService
{
    /// <summary>
    /// Generic API response wrapper
    /// </summary>
    /// <typeparam name="T">Type of data being returned</typeparam>
    public class ApiResponse<T>
    {
        /// <summary>
        /// Indicates if the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Human-readable message about the operation result
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// The actual data payload (null if operation failed)
        /// </summary>
        public T? Data { get; set; }

        /// <summary>
        /// List of validation or processing errors (null if no errors)
        /// </summary>
        public List<string>? Errors { get; set; }

        /// <summary>
        /// Timestamp when the response was generated
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Service metadata
        /// </summary>
        public ServiceMetadata ServiceInfo { get; set; } = new ServiceMetadata();
    }

    /// <summary>
    /// Service metadata information
    /// </summary>
    public class ServiceMetadata
    {
        public string OrgId { get; set; } = "95bd4e80-e002-4fe5-ab71-fa85aad9fec8";
        public string ProjectId { get; set; } = "c146ce5e-9e07-49d9-8d30-a184f2c17e32";
        public string ServiceId { get; set; } = "SVC-01";
        public string ServiceName { get; set; } = "Medication Service";
        public string Version { get; set; } = "1.0.0";
    }
}