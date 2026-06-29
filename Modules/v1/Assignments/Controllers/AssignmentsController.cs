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
    [Route("api/v{version:apiVersion}/assignments")]
    [ApiController]
    [Authorize]
    public class AssignmentController : ControllerBase
    {
        private readonly AssignmentService _assignmentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AssignmentController(AssignmentService assignmentService, UserManager<ApplicationUser> userManager)
        {
            _assignmentService = assignmentService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        [HttpGet("teacher")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        public async Task<IActionResult> GetTeacherAssignments(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.GetTeacherAssignmentsAsync(user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignments fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves full details of a single assignment by ID.
        /// </summary>
        /// <remarks>Accessible to Teacher, HeadTeacher, and SchoolManagers. Returns the complete assignment data including title, description, due date, and all related IDs.</remarks>
        [HttpGet("teacher/{assignmentId}")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<AssignmentDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeacherAssignmentById(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.GetTeacherAssignmentByIdAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignment fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new assignment by the authenticated teacher.
        /// </summary>
        /// <remarks>Accessible to Teacher role only. The teacher's ID and school are resolved from the token.</remarks>
        [HttpPost("teacher")]
        [Authorize(Roles = RoleNames.Teacher)]
        [ProducesResponseType(typeof(ApiResponse<AssignmentDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateAssignment([FromBody] AssignmentUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.CreateAssignmentAsync(user?.Id ?? string.Empty, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignment created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates an existing assignment by the teacher who owns it.
        /// </summary>
        /// <remarks>Accessible to Teacher role only. Only the teacher who created the assignment can update it.</remarks>
        [HttpPut("teacher/{assignmentId}")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<AssignmentDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAssignment(string assignmentId, [FromBody] AssignmentUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.UpdateAssignmentAsync(user?.Id ?? string.Empty, assignmentId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignment updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Soft-deletes an assignment by ID.
        /// </summary>
        /// <remarks>Accessible to Teacher and SchoolManagers. Marks the assignment as deleted without removing it from the database.</remarks>
        [HttpDelete("teacher/{assignmentId}")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteAssignment(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _assignmentService.DeleteAssignmentAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(true, "Assignment deleted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetStudentAssignments(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.GetStudentAssignmentsAsync(user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignments fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/{assignmentId}")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetStudentAssignmentById(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.GetStudentAssignmentByIdAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignment fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/{assignmentId}/can-submit")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> CanStudentSubmit(string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.CanStudentSubmitAsync(user?.Id ?? string.Empty, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Submission eligibility checked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("guardian/students/{studentId}")]
        [Authorize(Roles = RoleNames.Guardian)]
        public async Task<IActionResult> GetGuardianStudentAssignments(string studentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.GetGuardianStudentAssignmentsAsync(user?.Id ?? string.Empty, studentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignments fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("guardian/students/{studentId}/{assignmentId}")]
        [Authorize(Roles = RoleNames.Guardian)]
        public async Task<IActionResult> GetGuardianStudentAssignmentById(string studentId, string assignmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.GetGuardianStudentAssignmentByIdAsync(user?.Id ?? string.Empty, studentId, assignmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignment fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new assignment by a school admin or superadmin for any teacher.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Requires SchoolId and TeacherId in the request body.</remarks>
        [HttpPost("admin")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<AssignmentDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateAssignmentByAdmin([FromBody] AssignmentAdminCreateDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _assignmentService.CreateAssignmentByAdminAsync(user?.Id ?? string.Empty, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Assignment created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Fetches all assignments for an entire school and academic year.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Returns all non-deleted assignments across all sections and subjects.</remarks>
        [HttpGet("admin/school")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<List<AssignmentListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdminSchoolAssignments([FromQuery] string schoolId, [FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _assignmentService.GetAdminSchoolAssignmentsAsync(schoolId, academicYearId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School assignments fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Fetches assignments for a specific section.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Returns all non-deleted assignments for the given section.</remarks>
        [HttpGet("admin/section")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<List<AssignmentListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdminSectionAssignments([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _assignmentService.GetAdminSectionAssignmentsAsync(schoolId, academicYearId, sectionId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Section assignments fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Fetches assignments for a specific subject within a section.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Returns all non-deleted assignments filtered by section and subject.</remarks>
        [HttpGet("admin/subject")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<List<AssignmentListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdminSubjectAssignments([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, [FromQuery] string subjectId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _assignmentService.GetAdminSubjectAssignmentsAsync(schoolId, academicYearId, sectionId, subjectId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Subject assignments fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Fetches assignments for a specific academic class.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Returns all non-deleted assignments for the given class across all its sections.</remarks>
        [HttpGet("admin/class")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<List<AssignmentListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAdminClassAssignments([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string academicClassId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _assignmentService.GetAdminClassAssignmentsAsync(schoolId, academicYearId, academicClassId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Class assignments fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("practical-calculation")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        public async Task<IActionResult> GetAssignmentsForPracticalCalculation([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, [FromQuery] string subjectId, [FromQuery] DateTime? dueBefore = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _assignmentService.GetAssignmentsForPracticalCalculationAsync(schoolId, academicYearId, sectionId, subjectId, dueBefore, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Practical calculation assignments fetched successfully."));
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
