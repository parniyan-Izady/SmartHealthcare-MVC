using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.ViewModels.Staff;

public class StaffMemberViewModel
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
