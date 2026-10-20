namespace SmartHealthcare.Application.Common.Exceptions;

public class StaffMemberNotFoundException : NotFoundException
{
    public StaffMemberNotFoundException(Guid staffMemberId)
        : base("StaffMember", staffMemberId)
    {
    }
}
