using System.ComponentModel.DataAnnotations;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.ViewModels.Staff;

public class EditStaffViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [Display(Name = "Email Address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required.")]
    [Display(Name = "Role")]
    public UserRole Role { get; set; }

    public bool CanChangeRole { get; set; }
    public List<UserRole> AvailableRoles { get; set; } = new();
}
