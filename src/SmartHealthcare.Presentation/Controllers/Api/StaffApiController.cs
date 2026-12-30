using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.DTOs;
using SmartHealthcare.Application.Features.Staff.Commands.CreateStaff;
using SmartHealthcare.Application.Features.Staff.Commands.DeleteStaff;
using SmartHealthcare.Application.Features.Staff.Commands.ResetStaffPassword;
using SmartHealthcare.Application.Features.Staff.Commands.ToggleStaffStatus;
using SmartHealthcare.Application.Features.Staff.Commands.UpdateStaff;
using SmartHealthcare.Application.Features.Staff.Queries.GetStaffMemberById;
using SmartHealthcare.Application.Features.Staff.Queries.GetStaffMembers;
using SmartHealthcare.Domain.Enums;

namespace SmartHealthcare.Presentation.Controllers.Api;

[Route("api/staff")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class StaffApiController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ILogger<StaffApiController> _logger;

    public StaffApiController(ISender sender, ILogger<StaffApiController> logger)
    {
        _sender = sender;
        _logger = logger;
    }

    public sealed record StaffItemResponse(
        Guid Id,
        string Email,
        string? PhoneNumber,
        string Role,
        bool IsActive,
        DateTime CreatedAtUtc);

    public sealed record CreateStaffRequest(
        string Email,
        string PhoneNumber,
        string Password,
        string Role);

    public sealed record UpdateStaffRequest(
        string Email,
        string PhoneNumber,
        string Role);

    public sealed record ResetPasswordRequest(string NewPassword);

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var staffMembers = await _sender.Send(new GetStaffMembersQuery(), ct);
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var mapped = staffMembers
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StaffItemResponse(s.Id, s.Email, s.PhoneNumber, s.Role.ToString(), s.IsActive, s.CreatedAtUtc))
            .ToList();

        return Ok(new PagedResult<StaffItemResponse>(mapped, staffMembers.Count, page, pageSize));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        try
        {
            var staff = await _sender.Send(new GetStaffMemberByIdQuery(id), ct);
            return Ok(new StaffItemResponse(
                staff.Id,
                staff.Email,
                staff.PhoneNumber,
                staff.Role.ToString(),
                staff.IsActive,
                staff.CreatedAtUtc));
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while loading the staff member.");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStaffRequest request, CancellationToken ct)
    {
        try
        {
            if (!TryParseStaffRole(request.Role, out var role))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Please select a valid staff role (Receptionist or Admin).");
            }

            var id = await _sender.Send(new CreateStaffCommand(request.Email, request.PhoneNumber, request.Password, role), ct);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while creating the staff account.");
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStaffRequest request, CancellationToken ct)
    {
        try
        {
            if (!TryParseStaffRole(request.Role, out var role))
            {
                return ErrorResult(StatusCodes.Status400BadRequest, "Please select a valid staff role (Receptionist or Admin).");
            }

            await _sender.Send(new UpdateStaffCommand(id, request.Email, request.PhoneNumber, role), ct);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while updating the staff account.");
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await _sender.Send(new DeleteStaffCommand(id), ct);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while deleting the staff member.");
        }
    }

    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> ToggleStatus(Guid id, CancellationToken ct)
    {
        try
        {
            await _sender.Send(new ToggleStaffStatusCommand(id), ct);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while changing staff status.");
        }
    }

    [HttpPost("{id:guid}/reset-password")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        try
        {
            await _sender.Send(new ResetStaffPasswordCommand(id, request.NewPassword), ct);
            return NoContent();
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while resetting the password.");
        }
    }

    private static bool TryParseStaffRole(string? value, out UserRole role)
    {
        role = default;
        if (string.IsNullOrWhiteSpace(value)) return false;

        if (int.TryParse(value, out var numeric) && Enum.IsDefined(typeof(UserRole), numeric))
        {
            role = (UserRole)numeric;
        }
        else if (!Enum.TryParse(value, ignoreCase: true, out role) || !Enum.IsDefined(typeof(UserRole), role))
        {
            return false;
        }

        return role is UserRole.Receptionist or UserRole.Admin;
    }
}
