using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Guardians.Models.Dtos;
using SchoolManagement.Modules.v1.Guardians.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Guardians.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/guardian-links")]
    [ApiController]
    [Authorize]
    public class GuardianLinkController : ControllerBase
    {
        private readonly GuardianLinkService _guardianLinkService;
        private readonly UserManager<ApplicationUser> _userManager;

        public GuardianLinkController(GuardianLinkService guardianLinkService, UserManager<ApplicationUser> userManager)
        {
            _guardianLinkService = guardianLinkService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all student links for a guardian. Accessible to SuperAdmin, SchoolAdmin, HeadTeacher, and the guardian.
        /// </summary>
        [HttpGet("guardian/{guardianId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<GuardianLinkDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetGuardianLinks(string guardianId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _guardianLinkService.GetGuardianLinksAsync(guardianId, cancellationToken);
                return Ok(ApiResponse<List<GuardianLinkDto>>.SuccessResponse(result, "Guardian links fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a guardian-student link. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<GuardianLinkDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateLink([FromBody] CreateGuardianLinkDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _guardianLinkService.CreateLinkAsync(request, cancellationToken);
                return Ok(ApiResponse<GuardianLinkDto>.SuccessResponse(result, "Guardian link created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Removes a guardian-student link. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpDelete("{guardianStudentLinkId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveLink(string guardianStudentLinkId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _guardianLinkService.RemoveLinkAsync(guardianStudentLinkId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(true, "Guardian link removed successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Sets a guardian link as the primary guardian for a student. Accessible to SuperAdmin, SchoolAdmin, and the guardian.
        /// </summary>
        [HttpPost("{guardianStudentLinkId}/set-primary")]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<GuardianLinkDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SetPrimary(string guardianStudentLinkId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _guardianLinkService.SetPrimaryLinkAsync(guardianStudentLinkId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<GuardianLinkDto>.SuccessResponse(result, "Primary guardian link set successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpPost("requests")]
        [Authorize(Roles = RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<GuardianLinkRequestDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateLinkRequest([FromBody] CreateGuardianLinkRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _guardianLinkService.CreateLinkRequestAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<GuardianLinkRequestDto>.SuccessResponse(result, "Guardian link request created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all pending guardian link requests for a school. Accessible to SuperAdmin, SchoolAdmin, and HeadTeacher.
        /// </summary>
        [HttpGet("requests/pending")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [ProducesResponseType(typeof(ApiResponse<List<GuardianLinkRequestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingBySchool([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _guardianLinkService.GetPendingLinkRequestsBySchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<List<GuardianLinkRequestDto>>.SuccessResponse(result, "Pending guardian link requests fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Approves a pending guardian link request and creates the link. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("requests/{guardianStudentLinkRequestId}/approve")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<GuardianLinkRequestDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ApproveLinkRequest(string guardianStudentLinkRequestId, [FromBody] GuardianLinkRequestReviewDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ReviewedByUserId = user?.Id ?? string.Empty;
                var result = await _guardianLinkService.ApproveLinkRequestAsync(guardianStudentLinkRequestId, request, cancellationToken);
                return Ok(ApiResponse<GuardianLinkRequestDto>.SuccessResponse(result, "Guardian link request approved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Rejects a pending guardian link request with an optional reason. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("requests/{guardianStudentLinkRequestId}/reject")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<GuardianLinkRequestDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RejectLinkRequest(string guardianStudentLinkRequestId, [FromBody] GuardianLinkRequestReviewDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ReviewedByUserId = user?.Id ?? string.Empty;
                var result = await _guardianLinkService.RejectLinkRequestAsync(guardianStudentLinkRequestId, request, cancellationToken);
                return Ok(ApiResponse<GuardianLinkRequestDto>.SuccessResponse(result, "Guardian link request rejected successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\

    }
}
