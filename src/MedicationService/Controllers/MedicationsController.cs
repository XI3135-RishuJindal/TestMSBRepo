using FluentValidation;
using MedicationService.Models;
using Microsoft.AspNetCore.Mvc;

namespace MedicationService.Controllers;

/// <summary>
/// Controller for handling medication data submissions.
/// </summary>
[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class MedicationsController : ControllerBase
{
    private readonly IValidator<MedicationRequest> _validator;
    private readonly ILogger<MedicationsController> _logger;

    public MedicationsController(
        IValidator<MedicationRequest> validator,
        ILogger<MedicationsController> logger)
    {
        _validator = validator;
        _logger = logger;
    }

    /// <summary>
    /// Submit medication data.
    /// </summary>
    /// <param name="request">The medication data to submit.</param>
    /// <returns>A response indicating success or failure.</returns>
    /// <response code="200">Medication data submitted successfully.</response>
    /// <response code="400">Validation failed for the submitted data.</response>
    /// <response code="500">An internal server error occurred.</response>
    [HttpPost]
    [ProducesResponseType(typeof(MedicationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SubmitMedication([FromBody] MedicationRequest request)
    {
        try
        {
            _logger.LogInformation("Received medication submission request");

            // Validate the request
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Validation failed for medication submission: {Errors}",
                    string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

                var errorResponse = new ErrorResponse
                {
                    ErrorCode = "VALIDATION_ERROR",
                    Message = "One or more validation errors occurred.",
                    ValidationErrors = validationResult.Errors
                        .Select(e => new ValidationError
                        {
                            Field = e.PropertyName,
                            Message = e.ErrorMessage
                        })
                        .ToList()
                };

                return BadRequest(errorResponse);
            }

            // Generate medication ID if not provided
            var medicationId = request.MedicationId ?? Guid.NewGuid().ToString();

            _logger.LogInformation("Medication data submitted successfully. MedicationId: {MedicationId}", medicationId);

            var response = MedicationResponse.SuccessResponse(medicationId);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing medication submission");

            var errorResponse = new ErrorResponse
            {
                ErrorCode = "INTERNAL_ERROR",
                Message = "An unexpected error occurred while processing your request."
            };

            return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
        }
    }
}
