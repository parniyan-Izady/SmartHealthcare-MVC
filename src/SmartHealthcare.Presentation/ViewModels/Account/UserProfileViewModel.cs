using System.ComponentModel.DataAnnotations;

namespace SmartHealthcare.Presentation.ViewModels.Account;

public class UserProfileViewModel
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(20, MinimumLength = 7, ErrorMessage = "Phone number must be between 7 and 20 characters.")]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    // Role-specific and system details
    public string? NationalCode { get; set; }
    public string? MedicalLicenseNumber { get; set; }
    public string? MedicalSpecialty { get; set; }
    public decimal? ConsultationFee { get; set; }
    public string? OfficeAddress { get; set; }
    public string? InsuranceNumber { get; set; }
    public string? BloodGroup { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
