using MedicationService.Models;

namespace MedicationService.Services
{
    /// <summary>
    /// Interface for medication service operations
    /// </summary>
    public interface IMedicationService
    {
        /// <summary>
        /// Processes a medication submission request
        /// </summary>
        /// <param name="request">The medication request to process</param>
        /// <returns>A response indicating the result of the operation</returns>
        Task<MedicationResponse> ProcessMedicationAsync(MedicationRequest request);
    }
}