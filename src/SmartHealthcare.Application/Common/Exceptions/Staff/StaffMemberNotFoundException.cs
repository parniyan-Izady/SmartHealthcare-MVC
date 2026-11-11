namespace SmartHealthcare.Application.Common.Exceptions;

public class StaffMemberNotFoundException : NotFoundException
{
    public Guid StaffMemberId => (Guid)Key;

    public StaffMemberNotFoundException(Guid staffMemberId)
        : base("StaffMember", staffMemberId) { }
}
