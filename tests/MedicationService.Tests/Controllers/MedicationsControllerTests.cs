using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using MedicationService.Controllers;
using MedicationService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace MedicationService.Tests.Controllers;

public class MedicationsControllerTests
{
    private readonly Mock<IValidator<MedicationRequest>> _validatorMock;
    private readonly Mock<ILogger<MedicationsController>> _loggerMock;
    private readonly MedicationsController _controller;

    public MedicationsControllerTests()
    {
        _validatorMock = new Mock<IValidator<MedicationRequest>>();
        _loggerMock = new Mock<ILogger<MedicationsController>>();
        _controller = new MedicationsController(_validatorMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task SubmitMedication_WithValidRequest_ReturnsOkResult()
    {
        // Arrange
        var request = CreateValidRequest();
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<MedicationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Act
        var result = await _controller.SubmitMedication(request);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<MedicationResponse>().Subject;
        response.Success.Should().BeTrue();
        response.Message.Should().Be("Medication data submitted successfully.");
        response.MedicationId.Should().Be(request.MedicationId);
    }

    [Fact]
    public async Task SubmitMedication_WithValidRequest_GeneratesMedicationIdWhenNotProvided()
    {
        // Arrange
        var request = CreateValidRequest();
        request.MedicationId = null;
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<MedicationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Act
        var result = await _controller.SubmitMedication(request);

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<MedicationResponse>().Subject;
        response.Success.Should().BeTrue();
        response.MedicationId.Should().NotBeNullOrEmpty();
        Guid.TryParse(response.MedicationId, out _).Should().BeTrue();
    }

    [Fact]
    public async Task SubmitMedication_WithInvalidRequest_ReturnsBadRequest()
    {
        // Arrange
        var request = new MedicationRequest();
        var validationFailures = new List<ValidationFailure>
        {
            new("Name", "Medication name is required."),
            new("Dosage", "Dosage is required.")
        };
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<MedicationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(validationFailures));

        // Act
        var result = await _controller.SubmitMedication(request);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var errorResponse = badRequestResult.Value.Should().BeOfType<ErrorResponse>().Subject;
        errorResponse.ErrorCode.Should().Be("VALIDATION_ERROR");
        errorResponse.ValidationErrors.Should().HaveCount(2);
        errorResponse.ValidationErrors.Should().Contain(e => e.Field == "Name");
        errorResponse.ValidationErrors.Should().Contain(e => e.Field == "Dosage");
    }

    [Fact]
    public async Task SubmitMedication_WhenExceptionOccurs_ReturnsInternalServerError()
    {
        // Arrange
        var request = CreateValidRequest();
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<MedicationRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Test exception"));

        // Act
        var result = await _controller.SubmitMedication(request);

        // Assert
        var statusCodeResult = result.Should().BeOfType<ObjectResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(500);
        var errorResponse = statusCodeResult.Value.Should().BeOfType<ErrorResponse>().Subject;
        errorResponse.ErrorCode.Should().Be("INTERNAL_ERROR");
    }

    [Fact]
    public async Task SubmitMedication_WithValidRequest_SetsTimestamp()
    {
        // Arrange
        var request = CreateValidRequest();
        var beforeCall = DateTime.UtcNow;
        _validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<MedicationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Act
        var result = await _controller.SubmitMedication(request);
        var afterCall = DateTime.UtcNow;

        // Assert
        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<MedicationResponse>().Subject;
        response.Timestamp.Should().BeOnOrAfter(beforeCall);
        response.Timestamp.Should().BeOnOrBefore(afterCall);
    }

    private static MedicationRequest CreateValidRequest()
    {
        return new MedicationRequest
        {
            MedicationId = "MED-001",
            Name = "Aspirin",
            Dosage = "500mg",
            Frequency = "Twice daily",
            PatientId = "PAT-001",
            PrescriberId = "DOC-001",
            PrescriptionDate = DateTime.UtcNow.AddDays(-1),
            ExpirationDate = DateTime.UtcNow.AddMonths(6),
            Notes = "Take with food"
        };
    }
}
