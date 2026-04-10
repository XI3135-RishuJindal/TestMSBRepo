using MedicationService.Models;

namespace MedicationService.Services
{
    /// <summary>
    /// Service for processing medication submissions
    /// </summary>
    public class MedicationService : IMedicationService
    {
        private readonly ILogger<MedicationService> _logger;

        public MedicationService(ILogger<MedicationService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Processes a medication submission request
        /// </summary>
        /// <param name="request">The medication request to process</param>
        /// <returns>A response indicating the result of the operation</returns>
        public async Task<MedicationResponse> ProcessMedicationAsync(MedicationRequest request)
        {
            try
            {
                _logger.LogInformation("Processing medication submission for {MedicationName}", request.Name);

                // Generate a unique ID for the medication record
                var medicationId = Guid.NewGuid().ToString();

                // Simulate processing time
                await Task.Delay(100);

                // TODO: In a real implementation, this would save to a database or send to another service
                // For now, we just log the successful processing

                _logger.LogInformation("Successfully processed medication {MedicationId} for {MedicationName}", 
                    medicationId, request.Name);

                return new MedicationResponse
                {
                    Success = true,
                    Message = "Medication data successfully processed",
                    MedicationId = medicationId,
                    ProcessedAt = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing medication submission for {MedicationName}", request.Name);
                throw;
            }
        }
    }
}