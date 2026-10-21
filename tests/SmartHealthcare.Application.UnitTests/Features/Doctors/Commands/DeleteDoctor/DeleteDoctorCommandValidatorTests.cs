using FluentValidation.TestHelper;
using SmartHealthcare.Application.Features.Doctors.Commands.DeleteDoctor;
using Xunit;

namespace SmartHealthcare.Application.UnitTests.Features.Doctors.Commands.DeleteDoctor;

public class DeleteDoctorCommandValidatorTests
{
    private readonly DeleteDoctorCommandValidator _validator = new();

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveValidationError()
    {
        var command = new DeleteDoctorCommand(Guid.Empty);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new DeleteDoctorCommand(Guid.NewGuid());
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
