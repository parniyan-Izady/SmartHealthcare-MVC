using FluentValidation;

namespace SmartHealthcare.Application.Features.Patients.Queries.GetPatientReports;

public class GetPatientReportsQueryValidator : AbstractValidator<GetPatientReportsQuery>
{
    public GetPatientReportsQueryValidator()
    {
        When(x => x.DoctorId.HasValue, () =>
        {
            RuleFor(x => x.DoctorId!.Value)
                .NotEqual(Guid.Empty).WithMessage("Doctor ID cannot be empty when provided.");
        });
    }
}
