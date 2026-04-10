using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using MedicationService.Models;
using MedicationService.Services;

namespace MedicationService.Controllers
{
    /// <summary>
    /// Controller for handling medication-related operations
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Produces("application/json")]
    public class MedicationsController : ControllerBase
    {
        private readonly IMedicationService _medicationService;
        private readonly IValidator<MedicationRequest> _validator;
        private readonly ILogger<MedicationsController> _logger;

        public MedicationsController(
            IMedicationService medicationService,
            IValidator<MedicationRequest> validator,
            ILogger<MedicationsController> logger)
        {
            _medicationService = medicationService;
            _validator = validator;
            _logger = logger;
        }

        /// <summary>
        /// Submits medication data for processing
        /// </summary>
        /// <param name="request">The medication data to submit</param>
        /// <returns>A response indicating the result of the submission</returns>
        /// <response code="200">Medication data was successfully processed</response>
        /// <response code="400">The request data is invalid</response>
        /// <response code="500">An internal server error occurred</response>
        [HttpPost]
        [ProducesResponseType(typeof(MedicationResponse), 200)]
        [ProducesResponseType(typeof(ErrorResponse), 400)]
        [ProducesResponseType(typeof(ErrorResponse), 500)]
        public async Task<IActionResult> SubmitMedication([FromBody] MedicationRequest request)
        {
            try
            {
                _logger.LogInformation("Received medication submission request for {MedicationName}", request?.Name ?? "Unknown");

                // Validate the request
                var validationResult = await _validator.ValidateAsync(request);
                if (!validationResult.IsValid)
                {
                    var errorResponse = new ErrorResponse
                    {
                        Message = "Validation failed",
                        Errors = validationResult.Errors.Select(e => new ValidationError
                        {
                            Field = e.PropertyName,
                            Message = e.ErrorMessage
                        }).ToList()
                    };

                    _logger.LogWarning("Validation failed for medication submission: {ValidationErrors}", 
                        string.Join(", ", errorResponse.Errors.Select(e => $"{e.Field}: {e.Message}")));

                    return BadRequest(errorResponse);
                }

                // Process the medication
                var response = await _medicationService.ProcessMedicationAsync(request);

                _logger.LogInformation("Successfully processed medication submission with ID {MedicationId}", response.MedicationId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while processing medication submission");

                var errorResponse = new ErrorResponse
                {
                    Message = "An internal server error occurred while processing the medication submission"
                };

                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// Health check endpoint to verify the service is running
        /// </summary>
        /// <returns>A simple health status response</returns>
        [HttpGet("health")]
        [ProducesResponseType(200)]
        public IActionResult HealthCheck()
        {
            return Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow });
        }
    }
}