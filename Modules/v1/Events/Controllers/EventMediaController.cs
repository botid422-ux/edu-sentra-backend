using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Infrastructure.Services.Jwt;
using SchoolManagement.Modules.v1.Events.Models.Dtos;
using SchoolManagement.Modules.v1.Events.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Events.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/event-media")]
    [ApiController]
    [Authorize]
    public class EventMediaController : ControllerBase
    {
        private readonly EventMediaService _eventMediaService;
        private readonly UserManager<ApplicationUser> _userManager;

        public EventMediaController(EventMediaService eventMediaService, UserManager<ApplicationUser> userManager)
        {
            _eventMediaService = eventMediaService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all media for an event. Visibility is enforced based on user's role and enrollments:
        /// Public — anyone in school; Private — only uploader/staff; Class — only enrolled students;
        /// AcademicYear — only students in that year.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<EventMediaDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByEvent([FromQuery] string eventId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var isStaff = User.IsInRole(RoleNames.SuperAdmin) || User.IsInRole(RoleNames.SchoolAdmin) || User.IsInRole(RoleNames.Teacher) || User.IsInRole(RoleNames.HeadTeacher);
                var result = await _eventMediaService.GetByEventAsync(eventId, user?.Id, isStaff, cancellationToken);
                return Ok(ApiResponse<List<EventMediaDto>>.SuccessResponse(result, "Event media fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Uploads media (photo/video/document) to an event.
        /// Students can upload only if the event allows it; Teachers and admins always can.
        /// Visibility: Public (entire school), Private (uploader+staff), Class (specific class), AcademicYear (specific year).
        /// The upload deadline closes for everyone.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Teacher + "," + RoleNames.Student)]
        [ProducesResponseType(typeof(ApiResponse<List<EventMediaDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Upload([FromBody] EventMediaUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var isStudent = User.IsInRole(RoleNames.Student);
                var result = await _eventMediaService.UploadAsync(request, user?.Id ?? string.Empty, isStudent, cancellationToken);
                return Ok(ApiResponse<List<EventMediaDto>>.SuccessResponse(result, "Event media uploaded successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates the visibility and target audience of event media. Accessible to SchoolManagers and Teachers.
        /// </summary>
        [HttpPut("{eventMediaId}/visibility")]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Teacher)]
        [ProducesResponseType(typeof(ApiResponse<EventMediaDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateVisibility(string eventMediaId, [FromQuery] VisibilityType visibilityType, [FromQuery] string? targetClassId = null, [FromQuery] string? targetAcademicYearId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _eventMediaService.UpdateVisibilityAsync(eventMediaId, schoolId, visibilityType, targetClassId, targetAcademicYearId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<EventMediaDto>.SuccessResponse(result, "Event media visibility updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Publishes event media, making it visible to all. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("{eventMediaId}/publish")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<EventMediaDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Publish(string eventMediaId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _eventMediaService.PublishAsync(eventMediaId, schoolId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<EventMediaDto>.SuccessResponse(result, "Event media published successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Unpublishes event media, reverting it to pending approval. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("{eventMediaId}/unpublish")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<EventMediaDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UnPublish(string eventMediaId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _eventMediaService.UnPublishAsync(eventMediaId, schoolId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<EventMediaDto>.SuccessResponse(result, "Event media unpublished successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Soft-deletes event media. Accessible to SchoolManagers and Teachers.
        /// </summary>
        [HttpDelete("{eventMediaId}")]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Teacher)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string eventMediaId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                await _eventMediaService.DeleteAsync(eventMediaId, schoolId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(true, "Event media deleted successfully."));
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
