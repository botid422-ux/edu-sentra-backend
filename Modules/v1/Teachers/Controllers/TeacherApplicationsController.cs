using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Dtos;
using SchoolManagement.Modules.v1.Teachers.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Teachers.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/teacher-applications")]
    [ApiController]
    [Authorize]
    public class TeacherApplicationController : ControllerBase
    {
        private readonly TeacherApplicationService _teacherApplicationService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherApplicationController(TeacherApplicationService teacherApplicationService, UserManager<ApplicationUser> userManager)
        {
            _teacherApplicationService = teacherApplicationService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        [HttpPost]
        [Authorize(Roles = RoleNames.Teacher)]
        public async Task<IActionResult> Create([FromBody] CreateTeacherApplicationDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ApplicationUserId = user?.Id ?? string.Empty;
                var result = await _teacherApplicationService.CreateAsync(request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher application created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //============================================================================================================================================\\
        [HttpGet("school")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> GetBySchool([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _teacherApplicationService.GetBySchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher applications fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("me")]
        [Authorize(Roles = RoleNames.Teacher)]
        public async Task<IActionResult> GetByUser(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _teacherApplicationService.GetByUserAsync(user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher applications fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPost("{teacherApplicationId}/approve")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        public async Task<IActionResult> Approve(string teacherApplicationId, [FromBody] TeacherApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ReviewedByUserId = user?.Id ?? string.Empty;
                var result = await _teacherApplicationService.ApproveAsync(teacherApplicationId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher application approved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPost("{teacherApplicationId}/reject")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        public async Task<IActionResult> Reject(string teacherApplicationId, [FromBody] TeacherApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ReviewedByUserId = user?.Id ?? string.Empty;
                var result = await _teacherApplicationService.RejectAsync(teacherApplicationId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher application rejected successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("{teacherApplicationId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> ValidateOwnership(string teacherApplicationId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _teacherApplicationService.ValidateApplicationOwnershipAsync(schoolId, teacherApplicationId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher application ownership validated successfully."));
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
