using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using MedicationService.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace MedicationService.Tests.Integration;

public class MedicationsIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public MedicationsIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostMedications_WithValidRequest_ReturnsOk()
    {
        // Arrange
        var request = CreateValidRequest();

        // Act
        var response = await _client.PostAsJsonAsync("/medications", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<MedicationResponse>();
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Message.Should().Be("Medication data submitted successfully.");
    }

    [Fact]
    public async Task PostMedications_WithInvalidRequest_ReturnsBadRequest()
    {
        // Arrange
        var request = new MedicationRequest(); // Empty request

        // Act
        var response = await _client.PostAsJsonAsync("/medications", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.ErrorCode.Should().Be("VALIDATION_ERROR");
        result.ValidationErrors.Should().NotBeEmpty();
    }

    [Fact]
    public async Task PostMedications_WithMissingName_ReturnsBadRequestWithValidationError()
    {
        // Arrange
        var request = CreateValidRequest();
        request.Name = null;

        // Act
        var response = await _client.PostAsJsonAsync("/medications", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.ValidationErrors.Should().Contain(e => e.Field == "Name");
    }

    [Fact]
    public async Task PostMedications_WithFuturePrescriptionDate_ReturnsBadRequest()
    {
        // Arrange
        var request = CreateValidRequest();
        request.PrescriptionDate = DateTime.UtcNow.AddDays(30);

        // Act
        var response = await _client.PostAsJsonAsync("/medications", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        result.Should().NotBeNull();
        result!.ValidationErrors.Should().Contain(e => e.Field == "PrescriptionDate");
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
