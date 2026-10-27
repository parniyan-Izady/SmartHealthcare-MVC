using System.ComponentModel.DataAnnotations;

namespace SmartHealthcare.Presentation.ViewModels.Account;

public class UserProfileViewModel
{
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام الزامی است.")]
    [StringLength(50, ErrorMessage = "نام نباید بیشتر از ۵۰ کاراکتر باشد.")]
    [Display(Name = "نام")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
    [StringLength(50, ErrorMessage = "نام خانوادگی نباید بیشتر از ۵۰ کاراکتر باشد.")]
    [Display(Name = "نام خانوادگی")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تلفن همراه الزامی است.")]
    [StringLength(20, MinimumLength = 7, ErrorMessage = "شماره تلفن باید بین ۷ تا ۲۰ کاراکتر باشد.")]
    [Display(Name = "شماره تلفن")]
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
