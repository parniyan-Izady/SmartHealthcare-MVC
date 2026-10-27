using System.ComponentModel.DataAnnotations;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.ViewModels.Patient;

public class CreatePatientViewModel
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    [DataType(DataType.Password)]
    [Display(Name = "Temporary Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "National code is required.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "National code must be exactly 10 digits.")]
    [Display(Name = "National Code (10 digits)")]
    public string NationalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of birth is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-25);

    [Required(ErrorMessage = "Gender is required.")]
    [Display(Name = "Gender")]
    public Gender Gender { get; set; } = Gender.Male;

    [Required(ErrorMessage = "Phone number is required.")]
    [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Medical insurance number cannot exceed 50 characters.")]
    [Display(Name = "Medical Insurance Number (Optional)")]
    public string? MedicalInsuranceNumber { get; set; }

    [StringLength(10, ErrorMessage = "Blood group cannot exceed 10 characters.")]
    [Display(Name = "Blood Group (Optional)")]
    public string? BloodGroup { get; set; }
}
