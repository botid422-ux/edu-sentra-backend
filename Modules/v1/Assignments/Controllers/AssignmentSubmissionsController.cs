using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Assignments.Models.Dtos;
using SchoolManagement.Modules.v1.Assignments.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Assignments.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/assignment-submissions")]
    [ApiController]
    [Authorize]
    public class AssignmentSubmissionController : ControllerBase
    {
        private readonly AssignmentSubmissionService _assignmentSubmissionService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AssignmentSubmissionController(AssignmentSubmissionService assignmentSubmissionService, UserManager<ApplicationUser> userManager)
        {
            _assignmentSubmissionService = assignmentSubmissionService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        [HttpPost("student")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> Submit([FromBody] SubmitAssignmentDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.SubmitAssignmentAsync(user?.Id ?? string.Empty, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignment submitted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPut("student/{submissionId}")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> UpdateStudentSubmission(string submissionId, [FromBody] UpdateStudentSubmissionDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.UpdateStudentSubmissionAsync(user?.Id ?? string.Empty, submissionId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Submission updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all submissions for a specific assignment. Accessible to Teacher, HeadTeacher, and SchoolManagers.
        /// </summary>
        [HttpGet("teacher/assignment/{assignmentId}")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<List<AssignmentSubmissionDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeacherAssignmentSubmissions(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.GetTeacherAssignmentSubmissionsAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Submissions fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets a single submission by ID. Accessible to Teacher, HeadTeacher, and SchoolManagers.
        /// </summary>
        [HttpGet("teacher/{submissionId}")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<AssignmentSubmissionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeacherAssignmentSubmissionById(string submissionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.GetTeacherAssignmentSubmissionByIdAsync(user?.Id ?? string.Empty, submissionId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Submission fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Marks a submission as checked. Accessible to Teacher, HeadTeacher, and SchoolManagers.
        /// </summary>
        [HttpPost("teacher/{submissionId}/mark-checked")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<AssignmentSubmissionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkChecked(string submissionId, [FromBody] MarkSubmissionCheckedDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.MarkSubmissionCheckedAsync(user?.Id ?? string.Empty, submissionId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Submission marked as checked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/assignment/{assignmentId}")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetStudentSubmissionByAssignment(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.GetStudentSubmissionByAssignmentAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Submission fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets completion summary for an assignment (total students, submitted count, checked count, percentage). Accessible to Teacher, HeadTeacher, and SchoolManagers.
        /// </summary>
        [HttpGet("teacher/assignment/{assignmentId}/completion-summary")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<AssignmentCompletionSummaryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAssignmentCompletionSummary(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.GetAssignmentCompletionSummaryAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Completion summary fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/completion-rate")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetStudentCompletionRate([FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.GetStudentAssignmentCompletionRateAsync(user?.Id ?? string.Empty, academicYearId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Completion rate fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets assignment completion rate before exam for a specific subject in a section. Accessible to Teacher, HeadTeacher, and SchoolManagers.
        /// </summary>
        [HttpGet("teacher/subject-completion-rate")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<CompletionRateDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSubjectCompletionRateBeforeExam([FromQuery] string sectionId, [FromQuery] string subjectId, [FromQuery] DateTime examDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.GetSubjectAssignmentCompletionRateBeforeExamAsync(user?.Id ?? string.Empty, sectionId, subjectId, examDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Subject completion rate fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/{submissionId}/validate-edit")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> ValidateSubmissionEditAllowed(string submissionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.ValidateSubmissionEditAllowedAsync(user?.Id ?? string.Empty, submissionId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Submission edit validation completed successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Validates whether the current user has access to view submissions for an assignment. Accessible to Teacher, HeadTeacher, and SchoolManagers.
        /// </summary>
        [HttpGet("teacher/assignment/{assignmentId}/validate-access")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateTeacherSubmissionAccess(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentSubmissionService.ValidateTeacherSubmissionAccessAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher submission access validated successfully."));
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
