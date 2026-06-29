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
    [Route("api/v{version:apiVersion}/guardian-applications")]
    [ApiController]
    [Authorize]
    public class GuardianApplicationController : ControllerBase
    {
        private readonly GuardianApplicationService _guardianApplicationService;
        private readonly UserManager<ApplicationUser> _userManager;

        public GuardianApplicationController(GuardianApplicationService guardianApplicationService, UserManager<ApplicationUser> userManager)
        {
            _guardianApplicationService = guardianApplicationService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a guardian application to be linked to a student. Accessible to guardians.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<GuardianApplicationDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] CreateGuardianApplicationDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ApplicationUserId = user?.Id ?? string.Empty;
                var result = await _guardianApplicationService.CreateAsync(request, cancellationToken);
                return Ok(ApiResponse<GuardianApplicationDto>.SuccessResponse(result, "Guardian application created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all guardian applications for a school. Accessible to SuperAdmin, SchoolAdmin, and HeadTeacher.
        /// </summary>
        [HttpGet("school")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [ProducesResponseType(typeof(ApiResponse<List<GuardianApplicationDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBySchool([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _guardianApplicationService.GetBySchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<List<GuardianApplicationDto>>.SuccessResponse(result, "Guardian applications fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets the current guardian's applications. Accessible to guardians.
        /// </summary>
        [HttpGet("me")]
        [Authorize(Roles = RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<GuardianApplicationDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyApplications(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _guardianApplicationService.GetByUserAsync(user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<List<GuardianApplicationDto>>.SuccessResponse(result, "Guardian applications fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Approves a guardian application and creates the guardian-student link. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("{guardianApplicationId}/approve")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<GuardianApplicationDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Approve(string guardianApplicationId, [FromBody] GuardianApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ReviewedByUserId = user?.Id ?? string.Empty;
                var result = await _guardianApplicationService.ApproveAsync(guardianApplicationId, request, cancellationToken);
                return Ok(ApiResponse<GuardianApplicationDto>.SuccessResponse(result, "Guardian application approved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Rejects a guardian application with an optional reason. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("{guardianApplicationId}/reject")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<GuardianApplicationDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Reject(string guardianApplicationId, [FromBody] GuardianApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ReviewedByUserId = user?.Id ?? string.Empty;
                var result = await _guardianApplicationService.RejectAsync(guardianApplicationId, request, cancellationToken);
                return Ok(ApiResponse<GuardianApplicationDto>.SuccessResponse(result, "Guardian application rejected successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Validates that a guardian application belongs to the specified school. Accessible to SuperAdmin, SchoolAdmin, and HeadTeacher.
        /// </summary>
        [HttpGet("{guardianApplicationId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string guardianApplicationId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _guardianApplicationService.ValidateApplicationOwnershipAsync(schoolId, guardianApplicationId, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(result, "Guardian application ownership validated successfully."));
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
