using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Doctors.Commands.UpdateDoctor;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Doctors.Commands.UpdateDoctor;

public class UpdateDoctorCommandValidatorTests
{
    private readonly UpdateDoctorCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new UpdateDoctorCommand(Guid.Empty, "John", "Doe", "Cardio", 100m, "Address");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenFeeIsNegative_ShouldHaveValidationError()
    {
        var command = new UpdateDoctorCommand(Guid.NewGuid(), "John", "Doe", "Cardio", -1m, "Address");
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ConsultationFee);
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new UpdateDoctorCommand(Guid.NewGuid(), "John", "Doe", "Cardiology", 120m, "Main Clinic");
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
