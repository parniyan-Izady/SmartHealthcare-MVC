using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartHealthcare.Application.Common.Exceptions;
using SmartHealthcare.Domain.Exceptions;

namespace SmartHealthcare.Presentation.Controllers.Api;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult ErrorResult(int statusCode, string message)
        => StatusCode(statusCode, new { message });

    protected IActionResult HandleException(Exception ex, ILogger logger, string fallbackMessage)
    {
        switch (ex)
        {
            case ValidationException validationEx:
                var firstError = validationEx.Errors.FirstOrDefault()?.ErrorMessage;
                return StatusCode(StatusCodes.Status400BadRequest, new
                {
                    message = firstError ?? "Validation failed.",
                    errors = validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
                });
            case NotFoundException:
                return ErrorResult(StatusCodes.Status404NotFound, ex.Message);
            case ForbiddenAccessException:
                return ErrorResult(StatusCodes.Status403Forbidden, ex.Message);
            case DuplicateEmailException:
            case DuplicateMedicalLicenseException:
            case DuplicateNationalCodeException:
                return ErrorResult(StatusCodes.Status409Conflict, ex.Message);
            case UserRegistrationException regEx:
                return ErrorResult(StatusCodes.Status400BadRequest, regEx.Errors.FirstOrDefault() ?? regEx.Message);
            case UserCreationFailedException createEx:
                return ErrorResult(StatusCodes.Status400BadRequest, createEx.Errors.FirstOrDefault() ?? createEx.Message);
            case StaffOperationException staffEx:
                return ErrorResult(StatusCodes.Status400BadRequest, staffEx.Errors.FirstOrDefault() ?? staffEx.Message);
            case DbUpdateException dbEx when dbEx.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627):
                return ErrorResult(StatusCodes.Status409Conflict, "This time slot or record already exists.");
            case DomainException:
                return ErrorResult(StatusCodes.Status400BadRequest, ex.Message);
            default:
                logger.LogError(ex, "{FallbackMessage}", fallbackMessage);
                return ErrorResult(StatusCodes.Status500InternalServerError, fallbackMessage);
        }
    }
}
