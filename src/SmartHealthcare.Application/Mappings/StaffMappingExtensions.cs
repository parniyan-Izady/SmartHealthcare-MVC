using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Staff.Commands.UpdateStaff;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Application.Mappings;

public static class StaffMappingExtensions
{
    public static UpdateStaffMemberDto ToDto(this UpdateStaffCommand command, UserRole role)
    {
        return new UpdateStaffMemberDto(
            command.Id,
            command.Email,
            command.PhoneNumber,
            role
        );
    }
}
