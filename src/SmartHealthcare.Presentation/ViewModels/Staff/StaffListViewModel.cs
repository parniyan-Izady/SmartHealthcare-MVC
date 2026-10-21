namespace SmartHealthcare.Presentation.ViewModels.Staff;

public class StaffListViewModel
{
    public List<StaffMemberViewModel> StaffMembers { get; set; } = new();
    public bool CanCreateAdmin { get; set; }
    public bool IsSuperAdmin { get; set; }
}
