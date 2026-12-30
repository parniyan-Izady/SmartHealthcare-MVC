using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartHealthcare.Application.Common.Interfaces;
using SmartHealthcare.Application.Features.Auth.Commands.UpdateProfile;
using SmartHealthcare.Application.Features.Auth.Queries.GetProfile;

namespace SmartHealthcare.Presentation.Controllers.Api;

[Route("api/profile")]
public class ProfileApiController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<ProfileApiController> _logger;

    public ProfileApiController(
        ISender sender,
        ICurrentUserService currentUserService,
        ILogger<ProfileApiController> logger)
    {
        _sender = sender;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public sealed record UpdateProfileRequest(
        string FirstName,
        string LastName,
        string PhoneNumber,
        string? MedicalSpecialty,
        decimal? ConsultationFee,
        string? OfficeAddress);

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var userId = _currentUserService.UserId;
        if (!userId.HasValue)
        {
            return ErrorResult(StatusCodes.Status401Unauthorized, "Please log in.");
        }

        var profile = await _sender.Send(new GetProfileQuery(userId.Value), ct);
        if (profile is null)
        {
            return ErrorResult(StatusCodes.Status404NotFound, "User not found.");
        }

        return Ok(profile);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var userId = _currentUserService.UserId;
        if (!userId.HasValue)
        {
            return ErrorResult(StatusCodes.Status401Unauthorized, "Please log in.");
        }

        try
        {
            var session = await _sender.Send(
                new UpdateProfileCommand(
                    userId.Value,
                    request.FirstName,
                    request.LastName,
                    request.PhoneNumber,
                    request.MedicalSpecialty,
                    request.ConsultationFee,
                    request.OfficeAddress),
                ct);

            if (session is null)
            {
                return ErrorResult(StatusCodes.Status404NotFound, "User not found.");
            }

            return Ok(session);
        }
        catch (Exception ex)
        {
            return HandleException(ex, _logger, "An error occurred while updating your profile.");
        }
    }
}
