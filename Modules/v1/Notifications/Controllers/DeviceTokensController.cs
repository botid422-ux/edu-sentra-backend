using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notifications.Models.Dtos;
using SchoolManagement.Modules.v1.Notifications.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Notifications.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/device-tokens")]
    [ApiController]
    [Authorize]
    public class DeviceTokensController : ControllerBase
    {
        private readonly DeviceTokenService _deviceTokenService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DeviceTokensController(DeviceTokenService deviceTokenService, UserManager<ApplicationUser> userManager)
        {
            _deviceTokenService = deviceTokenService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Registers or updates a device token for push notifications for the current user.
        /// </summary>
        /// <param name="request">The device platform type and device token string.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The registered device token details.</returns>
        [HttpPost("register")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<DeviceTokenDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Register([FromBody] RegisterDeviceTokenDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _deviceTokenService.RegisterAsync(user?.Id ?? string.Empty, request, cancellationToken);
                return Ok(ApiResponse<DeviceTokenDto>.SuccessResponse(result, "Device token registered successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all active device tokens for the current user.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of active device tokens.</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<DeviceTokenDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyTokens(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _deviceTokenService.GetMyTokensAsync(user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<List<DeviceTokenDto>>.SuccessResponse(result, "Device tokens fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Deactivates a device token (e.g., when user logs out from a device).
        /// </summary>
        /// <param name="deviceTokenId">The unique identifier of the device token to deactivate.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A success response if the device token was deactivated.</returns>
        [HttpDelete("{deviceTokenId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Deactivate(string deviceTokenId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _deviceTokenService.DeactivateAsync(deviceTokenId, user?.Id ?? string.Empty, cancellationToken);
                if (!result)
                    return NotFound(new ApiErrorResponse(404, "Device token not found.", null, HttpContext.TraceIdentifier));
                return Ok(ApiResponse<object>.SuccessResponse(true, "Device token deactivated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
    }
}
