using FluentAssertions;
using MedicationService.Models;
using MedicationService.Validators;
using Xunit;

namespace MedicationService.Tests.Validators
{
    public class MedicationRequestValidatorTests
    {
        private readonly MedicationRequestValidator _validator;

        public MedicationRequestValidatorTests()
        {
            _validator = new MedicationRequestValidator();
        }

        [Fact]
        public void Validate_ValidRequest_ShouldPass()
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
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Fact]
        public void Validate_EmptyName_ShouldFail()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "",
                Dosage = "100mg",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            // Act
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(MedicationRequest.Name));
        }

        [Fact]
        public void Validate_InvalidDosage_ShouldFail()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Aspirin",
                Dosage = "invalid dosage",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            // Act
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(MedicationRequest.Dosage));
        }

        [Theory]
        [InlineData("10mg")]
        [InlineData("500ml")]
        [InlineData("2 tablets")]
        [InlineData("1.5g")]
        [InlineData("100mcg")]
        [InlineData("5 units")]
        [InlineData("3 drops")]
        public void Validate_ValidDosageFormats_ShouldPass(string dosage)
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Test Medication",
                Dosage = dosage,
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            // Act
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData("oral")]
        [InlineData("injection")]
        [InlineData("topical")]
        [InlineData("inhalation")]
        [InlineData("sublingual")]
        [InlineData("rectal")]
        [InlineData("transdermal")]
        public void Validate_ValidRoutes_ShouldPass(string route)
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Test Medication",
                Dosage = "10mg",
                Frequency = "twice daily",
                Route = route,
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            // Act
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public void Validate_InvalidRoute_ShouldFail()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Test Medication",
                Dosage = "10mg",
                Frequency = "twice daily",
                Route = "invalid route",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith"
            };

            // Act
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(MedicationRequest.Route));
        }

        [Fact]
        public void Validate_FuturePrescribedDate_ShouldFail()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Test Medication",
                Dosage = "10mg",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(1),
                PrescribedBy = "Dr. Smith"
            };

            // Act
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(MedicationRequest.PrescribedDate));
        }

        [Fact]
        public void Validate_TooLongNotes_ShouldFail()
        {
            // Arrange
            var request = new MedicationRequest
            {
                Name = "Test Medication",
                Dosage = "10mg",
                Frequency = "twice daily",
                Route = "oral",
                PrescribedDate = DateTime.UtcNow.AddDays(-1),
                PrescribedBy = "Dr. Smith",
                Notes = new string('a', 501) // 501 characters
            };

            // Act
            var result = _validator.Validate(request);

            // Assert
            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(e => e.PropertyName == nameof(MedicationRequest.Notes));
        }
    }
}