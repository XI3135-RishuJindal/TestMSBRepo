namespace MedicationService.Models;

/// <summary>
/// Represents the response returned after a medication submission.
/// </summary>
public class MedicationResponse
{
    /// <summary>
    /// Indicates whether the submission was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// A message describing the result of the operation.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// The medication ID associated with the submission.
    /// </summary>
    public string? MedicationId { get; set; }

    /// <summary>
    /// Timestamp when the submission was processed.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Creates a success response.
    /// </summary>
    public static MedicationResponse SuccessResponse(string medicationId)
    {
        return new MedicationResponse
        {
            Success = true,
            Message = "Medication data submitted successfully.",
            MedicationId = medicationId,
            Timestamp = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Creates an error response.
    /// </summary>
    public static MedicationResponse ErrorResponse(string message)
    {
        return new MedicationResponse
        {
            Success = false,
            Message = message,
            Timestamp = DateTime.UtcNow
        };
    }
}
