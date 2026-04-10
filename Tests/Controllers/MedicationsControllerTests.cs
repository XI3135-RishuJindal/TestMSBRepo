using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MedicationService.Controllers;
using MedicationService.Models;
using MedicationService.Services;
using Moq;
using Xunit;

namespace MedicationService.Tests.Controllers
{
    public class MedicationsControllerTests
    {
        private readonly Mock<IMedicationService> _medicationServiceMock;
        private readonly Mock<IValidator<MedicationRequest>> _validatorMock;
        private readonly Mock<ILogger<MedicationsController>> _loggerMock;
        private readonly MedicationsController _controller;

        public MedicationsControllerTests()
        {
            _medicationServiceMock = new Mock<IMedicationService>();
            _validatorMock = new Mock<IValidator<MedicationRequest>>();
            _loggerMock = new Mock<ILogger<MedicationsController>>();
            _controller = new MedicationsController(_medicationServiceMock.Object, _validatorMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task SubmitMedication_ValidRequest_ShouldReturnOkResult()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Aspirin",
                Dosage = "100mg",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            var validationResult = new FluentValidation.Results.ValidationResult();
            _validatorMock.Setup(v => v.ValidateAsync(request, default))
                .ReturnsAsync(validationResult);

            var expectedResponse = new MedicationResponse
            {
                Success = true,
                Message = "Medication data successfully processed",
                MedicationId = Guid.NewGuid().ToString(),
                ProcessedAt = DateTime.UtcNow
            };

            _medicationServiceMock.Setup(s => s.ProcessMedicationAsync(request))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.SubmitMedication(request);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Fact]
        public async Task SubmitMedication_InvalidRequest_ShouldReturnBadRequest()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "", // Invalid - empty name
                Dosage = "100mg",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            var validationResult = new FluentValidation.Results.ValidationResult();
            validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("Name", "Medication name is required"));

            _validatorMock.Setup(v => v.ValidateAsync(request, default))
                .ReturnsAsync(validationResult);

            // Act
            var result = await _controller.SubmitMedication(request);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            var errorResponse = badRequestResult!.Value as ErrorResponse;
            errorResponse!.Success.Should().BeFalse();
            errorResponse.Message.Should().Be("Validation failed");
            errorResponse.Errors.Should().HaveCount(1);
            errorResponse.Errors[0].Field.Should().Be("Name");
            errorResponse.Errors[0].Message.Should().Be("Medication name is required");
        }

        [Fact]
        public async Task SubmitMedication_ServiceThrowsException_ShouldReturnInternalServerError()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Aspirin",
                Dosage = "100mg",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            var validationResult = new FluentValidation.Results.ValidationResult();
            _validatorMock.Setup(v => v.ValidateAsync(request, default))
                .ReturnsAsync(validationResult);

            _medicationServiceMock.Setup(s => s.ProcessMedicationAsync(request))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _controller.SubmitMedication(request);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(500);
            var errorResponse = objectResult.Value as ErrorResponse;
            errorResponse!.Success.Should().BeFalse();
            errorResponse.Message.Should().Be("An internal server error occurred while processing the medication submission");
        }

        [Fact]
        public void HealthCheck_ShouldReturnOkResult()
        {
            // Act
            var result = _controller.HealthCheck();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            var response = okResult!.Value;
            response.Should().NotBeNull();
        }
    }
}