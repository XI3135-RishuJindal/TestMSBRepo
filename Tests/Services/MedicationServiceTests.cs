using FluentAssertions;
using Microsoft.Extensions.Logging;
using MedicationService.Models;
using MedicationService.Services;
using Moq;
using Xunit;

namespace MedicationService.Tests.Services
{
    public class MedicationServiceTests
    {
        private readonly Mock<ILogger<Services.MedicationService>> _loggerMock;
        private readonly Services.MedicationService _medicationService;

        public MedicationServiceTests()
        {
            _loggerMock = new Mock<ILogger<Services.MedicationService>>();
            _medicationService = new Services.MedicationService(_loggerMock.Object);
        }

        [Fact]
        public async Task ProcessMedicationAsync_ValidRequest_ShouldReturnSuccessResponse()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Aspirin",
                Dosage = "100mg",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith",
                Notes = "Take with food"
            };

            // Act
            var result = await _medicationService.ProcessMedicationAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Medication data successfully processed");
            result.MedicationId.Should().NotBeNullOrEmpty();
            result.ProcessedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public async Task ProcessMedicationAsync_ValidRequest_ShouldGenerateUniqueMedicationId()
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

            // Act
            var result1 = await _medicationService.ProcessMedicationAsync(request);
            var result2 = await _medicationService.ProcessMedicationAsync(request);

            // Assert
            result1.MedicationId.Should().NotBe(result2.MedicationId);
        }

        [Fact]
        public async Task ProcessMedicationAsync_ValidRequest_ShouldLogInformation()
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

            // Act
            await _medicationService.ProcessMedicationAsync(request);

            // Assert
            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Processing medication submission")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Successfully processed medication")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }
    }
}