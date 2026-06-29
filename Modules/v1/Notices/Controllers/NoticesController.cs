using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Infrastructure.Services.Jwt;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Dtos;
using SchoolManagement.Modules.v1.Notices.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Notices.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/notices")]
    [ApiController]
    [Authorize]
    public class NoticeController : ControllerBase
    {
        private readonly NoticeService _noticeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public NoticeController(NoticeService noticeService, UserManager<ApplicationUser> userManager)
        {
            _noticeService = noticeService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all notices for a school. Accessible to SchoolReaders, Teachers, Students, and Guardians.
        /// Optionally filter by only published or only currently active notices.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<NoticeDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBySchool([FromQuery] string schoolId, [FromQuery] bool onlyPublished = false, [FromQuery] bool onlyActiveNow = false, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _noticeService.GetBySchoolAsync(schoolId, onlyPublished, onlyActiveNow, cancellationToken);
                return Ok(ApiResponse<List<NoticeDto>>.SuccessResponse(result, "Notices fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets a single notice by ID. Accessible to SchoolReaders, Teachers, Students, and Guardians.
        /// Cross-school access is blocked via JWT school context validation.
        /// </summary>
        [HttpGet("{noticeId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string noticeId, CancellationToken cancellationToken = default)
        {
            try
            {
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _noticeService.GetByIdAsync(noticeId, schoolId, cancellationToken);
                return Ok(ApiResponse<NoticeDto>.SuccessResponse(result, "Notice fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new notice. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] NoticeUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _noticeService.CreateAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<NoticeDto>.SuccessResponse(result, "Notice created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates a notice. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school updates are blocked via JWT school context validation.
        /// </summary>
        [HttpPut("{noticeId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string noticeId, [FromBody] NoticeUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _noticeService.UpdateAsync(noticeId, schoolId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<NoticeDto>.SuccessResponse(result, "Notice updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Publishes a notice, making it visible based on its publish schedule. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school publish is blocked via JWT school context validation.
        /// </summary>
        [HttpPost("{noticeId}/publish")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Publish(string noticeId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _noticeService.PublishAsync(noticeId, schoolId, new NoticePublishDto
                {
                    PublishedByUserId = user?.Id ?? string.Empty
                }, cancellationToken);
                return Ok(ApiResponse<NoticeDto>.SuccessResponse(result, "Notice published successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Unpublishes a notice, hiding it from view. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school unpublish is blocked via JWT school context validation.
        /// </summary>
        [HttpPost("{noticeId}/unpublish")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<NoticeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UnPublish(string noticeId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _noticeService.UnPublishAsync(noticeId, schoolId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<NoticeDto>.SuccessResponse(result, "Notice unpublished successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Soft-deletes a notice. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school deletes are blocked via JWT school context validation.
        /// </summary>
        [HttpDelete("{noticeId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string noticeId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                await _noticeService.DeleteAsync(noticeId, schoolId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(true, "Notice deleted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Validates that a notice belongs to the specified school. Accessible to SchoolReaders.
        /// </summary>
        [HttpGet("{noticeId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string noticeId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _noticeService.ValidateNoticeOwnershipAsync(schoolId, noticeId, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(result, "Notice ownership validated successfully."));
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
