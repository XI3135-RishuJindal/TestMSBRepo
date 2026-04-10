using FluentAssertions;
using FluentValidation.TestHelper;
using MedicationService.Models;
using MedicationService.Validators;
using Xunit;

namespace MedicationService.Tests.Validators;

public class MedicationRequestValidatorTests
{
    private readonly MedicationRequestValidator _validator;

    public MedicationRequestValidatorTests()
    {
        _validator = new MedicationRequestValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var request = CreateValidRequest();
        request.Name = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Medication name is required.");
    }

    [Fact]
    public void Should_Have_Error_When_Name_Exceeds_MaxLength()
    {
        var request = CreateValidRequest();
        request.Name = new string('a', 201);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("Medication name must not exceed 200 characters.");
    }

    [Fact]
    public void Should_Have_Error_When_Dosage_Is_Empty()
    {
        var request = CreateValidRequest();
        request.Dosage = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Dosage)
            .WithErrorMessage("Dosage is required.");
    }

    [Fact]
    public void Should_Have_Error_When_Frequency_Is_Empty()
    {
        var request = CreateValidRequest();
        request.Frequency = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Frequency)
            .WithErrorMessage("Frequency is required.");
    }

    [Fact]
    public void Should_Have_Error_When_PatientId_Is_Empty()
    {
        var request = CreateValidRequest();
        request.PatientId = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.PatientId)
            .WithErrorMessage("Patient ID is required.");
    }

    [Fact]
    public void Should_Have_Error_When_PrescriberId_Is_Empty()
    {
        var request = CreateValidRequest();
        request.PrescriberId = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.PrescriberId)
            .WithErrorMessage("Prescriber ID is required.");
    }

    [Fact]
    public void Should_Have_Error_When_PrescriptionDate_Is_Null()
    {
        var request = CreateValidRequest();
        request.PrescriptionDate = null;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.PrescriptionDate)
            .WithErrorMessage("Prescription date is required.");
    }

    [Fact]
    public void Should_Have_Error_When_PrescriptionDate_Is_In_Future()
    {
        var request = CreateValidRequest();
        request.PrescriptionDate = DateTime.UtcNow.AddDays(7);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.PrescriptionDate)
            .WithErrorMessage("Prescription date cannot be in the future.");
    }

    [Fact]
    public void Should_Have_Error_When_ExpirationDate_Is_Before_PrescriptionDate()
    {
        var request = CreateValidRequest();
        request.PrescriptionDate = DateTime.UtcNow;
        request.ExpirationDate = DateTime.UtcNow.AddDays(-1);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.ExpirationDate)
            .WithErrorMessage("Expiration date must be after prescription date.");
    }

    [Fact]
    public void Should_Have_Error_When_Notes_Exceeds_MaxLength()
    {
        var request = CreateValidRequest();
        request.Notes = new string('a', 1001);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Notes)
            .WithErrorMessage("Notes must not exceed 1000 characters.");
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var request = CreateValidRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Not_Have_Error_When_Optional_Fields_Are_Null()
    {
        var request = CreateValidRequest();
        request.MedicationId = null;
        request.ExpirationDate = null;
        request.Notes = null;

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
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
