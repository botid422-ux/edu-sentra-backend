using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Attendance.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Attendance.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/attendance-reports")]
    [ApiController]
    [Authorize]
    public class AttendanceReportController : ControllerBase
    {
        private readonly AttendanceReportService _attendanceReportService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AttendanceReportController(AttendanceReportService attendanceReportService, UserManager<ApplicationUser> userManager)
        {
            _attendanceReportService = attendanceReportService;
            _userManager = userManager;
        }
        //============================================================================================================================================\\
        [HttpGet("student")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetStudentReport([FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceReportService.GetStudentAttendanceReportAsync(user?.Id ?? string.Empty, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Student attendance report fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/detail/{attendanceSessionId}")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetStudentAttendanceDetail(string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceReportService.GetStudentAttendanceDetailAsync(user?.Id ?? string.Empty, attendanceSessionId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Student attendance detail fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/percentage")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetStudentPercentage([FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceReportService.GetStudentAttendancePercentageAsync(user?.Id ?? string.Empty, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Student attendance percentage fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/leave-adjusted")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> GetLeaveAdjustedStudentReport([FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceReportService.GetApprovedLeaveAdjustedAttendanceReportAsync(user?.Id ?? string.Empty, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Leave-adjusted student attendance report fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("student/export")]
        [Authorize(Roles = RoleNames.Student)]
        public async Task<IActionResult> ExportStudentReport([FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceReportService.ExportStudentAttendanceReportAsync(user?.Id ?? string.Empty, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Student attendance report exported successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("section")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> GetSectionReport([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceReportService.GetSectionAttendanceReportAsync(schoolId, academicYearId, sectionId, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Section attendance report fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("section/percentage")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> GetSectionPercentage([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceReportService.GetSectionAttendancePercentageAsync(schoolId, academicYearId, sectionId, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Section attendance percentage fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("section/export")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> ExportSectionReport([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceReportService.ExportSectionAttendanceReportAsync(schoolId, academicYearId, sectionId, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Section attendance report exported successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("missing-sessions")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> GetMissingSessions([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceReportService.GetMissingAttendanceSessionsAsync(schoolId, academicYearId, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Missing attendance sessions fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("summary")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> GetSummary([FromQuery] string schoolId, [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceReportService.GetAttendanceSummaryByDateRangeAsync(schoolId, fromDate, toDate, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Attendance summary fetched successfully."));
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
