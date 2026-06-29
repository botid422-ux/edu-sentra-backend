using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Attendance.Models.Dtos;
using SchoolManagement.Modules.v1.Attendance.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Attendance.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/attendance")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceService _attendanceService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AttendanceController(AttendanceService attendanceService, UserManager<ApplicationUser> userManager)
        {
            _attendanceService = attendanceService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves the list of students enrolled in the section for a specific attendance session.
        /// </summary>
        /// <remarks>Accessible to users with Teacher, HeadTeacher, or SchoolManagers roles.
        /// Returns all active enrollments for the session with their current attendance status.
        /// If attendance has not been taken yet, status, studentAttendanceRecordId, createdAt,
        /// updatedAt, updatedByUserId, and markedAt will all be null.</remarks>
        /// <param name="attendanceSessionId">The unique identifier of the attendance session.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing the list of students with their attendance status for the session.</returns>
        [HttpGet("teacher/sessions/{attendanceSessionId}/students")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<AttendanceSessionStudentDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSessionStudents(string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceService.GetAttendanceSessionStudentsAsync(user?.Id ?? string.Empty, attendanceSessionId, cancellationToken);
                return Ok(ApiResponse<List<AttendanceSessionStudentDto>>.SuccessResponse(result, "Attendance session students fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves today's attendance sessions for a specific class (and optionally section) without creating new ones.
        /// </summary>
        /// <remarks>Accessible to users with Teacher or SchoolManagers roles. Returns all sessions for today
        /// for the given class. If the class has sections, provide sectionId to get section-specific sessions.
        /// If sectionId is omitted and the class has no sections, returns class-level sessions.
        /// This is a read-only endpoint — it does NOT create sessions. Use ensure-today first.</remarks>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicClassId">The unique identifier of the academic class.</param>
        /// <param name="sectionId">Optional section ID if the class has sections.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of today's attendance sessions for the specified class/section.</returns>
        [HttpGet("teacher/sessions/today")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<AttendanceSessionDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTodaySessions([FromQuery] string schoolId, [FromQuery] string academicClassId, [FromQuery] string? sectionId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceService.GetTodaySessionsAsync(schoolId, academicClassId, sectionId, cancellationToken);
                return Ok(ApiResponse<List<AttendanceSessionDto>>.SuccessResponse(result, "Today's sessions fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\
        /// <summary>
        /// Ensures attendance sessions exist for a class/section on a specific date.
        /// </summary>
        /// <remarks>Accessible to users with Teacher or SchoolManagers roles. Validates that the date is
        /// not a holiday, the weekday is a working day, and at least one teaching period is scheduled.
        /// Then creates attendance sessions for each teaching period that doesn't already have one.
        /// Returns period-wise data including subject name, teacher name, time, and session ID.</remarks>
        /// <param name="schoolId">The school identifier.</param>
        /// <param name="academicYearId">The academic year identifier.</param>
        /// <param name="classId">The academic class identifier.</param>
        /// <param name="sectionId">Optional section identifier (omit if class has no sections).</param>
        /// <param name="date">The date to ensure sessions for.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of periods with session details for the specified class/section/date.</returns>
        [HttpPost("teacher/sessions/ensure-today")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<ClassPeriodDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> EnsureTodaySessions([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, [FromQuery] string? sectionId, [FromQuery] DateOnly date, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceService.EnsureTodaySessionsAsync(schoolId, academicYearId, classId, sectionId, date, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<List<ClassPeriodDto>>.SuccessResponse(result, "Attendance sessions ensured successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves the currently authenticated teacher's full timetable for today with session status.
        /// </summary>
        /// <remarks>Accessible only to users with the Teacher role. Returns all periods the teacher is scheduled
        /// to teach today, including class/section names, subject, period number, start/end time, and whether
        /// an attendance session has already been created (and its status). If the session hasn't been created
        /// yet, AttendanceSessionId will be null — call create-current-period when ready to mark.</remarks>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The teacher's today timetable with session status for each period.</returns>
        [HttpGet("teacher/today-timetable")]
        [Authorize(Roles = RoleNames.Teacher)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<TeacherTodayTimetableItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeacherTodayTimetable([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceService.GetTeacherTodayTimetableAsync(user?.Id ?? string.Empty, schoolId, cancellationToken);
                return Ok(ApiResponse<List<TeacherTodayTimetableItemDto>>.SuccessResponse(result, "Today timetable fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\
        /// <summary>
        /// Creates or retrieves an attendance session for the teacher's current teaching period based on time.
        /// </summary>
        /// <remarks>Accessible only to users with the Teacher role. The system checks the current server time,
        /// finds the matching bell schedule slot, and creates an attendance session for the teacher's class
        /// in that period if one doesn't already exist. Returns an error if no active period matches the
        /// current time or if the teacher has no class scheduled for this period.</remarks>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The attendance session for the current period, or an error if no matching period is found.</returns>
        [HttpPost("teacher/sessions/create-current-period")]
        [Authorize(Roles = RoleNames.Teacher)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<AttendanceSessionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateCurrentPeriodSession([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceService.GetOrCreateCurrentPeriodSessionAsync(user?.Id ?? string.Empty, schoolId, cancellationToken);
                return Ok(ApiResponse<AttendanceSessionDto?>.SuccessResponse(result, "Current period session ready."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\
        /// <summary>
        /// Marks attendance for students in a given attendance session.
        /// </summary>
        /// <remarks>Accessible only to users with the Teacher role. The teacher must own the session and the
        /// session must not be locked. Accepts a list of student attendance records with their enrollment IDs
        /// and status (Present/Absent). Validates that all enrollment IDs belong to the session's section.
        /// If the session status was NotTaken, it is set to Open on first marking.</remarks>
        /// <param name="attendanceSessionId">The unique identifier of the attendance session to mark.</param>
        /// <param name="request">The list of student attendance records to mark.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing the updated attendance session details.</returns>
        [HttpPost("teacher/sessions/{attendanceSessionId}/mark")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<AttendanceSessionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkAttendance(string attendanceSessionId, [FromBody] MarkAttendanceRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceService.MarkAttendanceAsync(user?.Id ?? string.Empty, attendanceSessionId, request, cancellationToken);
                return Ok(ApiResponse<AttendanceSessionDto>.SuccessResponse(result, "Attendance marked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates attendance records for an existing attendance session.
        /// </summary>
        /// <remarks>Accessible only to users with the Teacher role. The teacher must own the session and the
        /// session must not be locked. Allows updating previously marked attendance records or adding new ones.
        /// Returns 409 if the session is already locked.</remarks>
        /// <param name="attendanceSessionId">The unique identifier of the attendance session to update.</param>
        /// <param name="request">The updated list of student attendance records.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing the updated attendance session details.</returns>
        [HttpPut("teacher/sessions/{attendanceSessionId}")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<AttendanceSessionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAttendance(string attendanceSessionId, [FromBody] MarkAttendanceRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceService.UpdateAttendanceAsync(user?.Id ?? string.Empty, attendanceSessionId, request, cancellationToken);
                return Ok(ApiResponse<AttendanceSessionDto>.SuccessResponse(result, "Attendance updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves all timetable periods for a class/section on a specific date with session status.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers role. Returns all periods (from the timetable) for the
        /// given class/section on the weekday of the specified date. Each period includes the subject,
        /// teacher name, time range, and whether an attendance session already exists (with its status).
        /// No sessions are created by this endpoint — it is read-only. Use the POST endpoint to create
        /// a session and load students for marking when ready.</remarks>
        /// <param name="schoolId">The school identifier.</param>
        /// <param name="academicYearId">The academic year identifier.</param>
        /// <param name="classId">The academic class identifier.</param>
        /// <param name="sectionId">Optional section identifier (omit if class has no sections).</param>
        /// <param name="date">The date to get periods for (weekday is derived from this date).</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of periods with session status for the specified class/section/date.</returns>
        [HttpGet("admin/class-periods")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<ClassPeriodDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetClassPeriods([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, [FromQuery] string? sectionId, [FromQuery] DateOnly date, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceService.GetClassPeriodsWithSessionStatusAsync(schoolId, academicYearId, classId, sectionId, date, cancellationToken);
                return Ok(ApiResponse<List<ClassPeriodDto>>.SuccessResponse(result, "Class periods fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Upserts attendance records for one or more students across attendance sessions.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers role. Accepts a list of records, each containing
        /// AttendanceSessionId, EnrollmentId, and Status (Present=1, Absent=2).
        /// Validates each session exists and is not locked. Validates each enrollment belongs to
        /// the session's school/year. Creates new records or updates existing ones.</remarks>
        /// <param name="request">The list of attendance records to upsert.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The count of upserted records.</returns>
        [HttpPost("admin/sessions/students")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> AdminUpsertAttendance([FromBody] AdminAttendanceUpsertRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _attendanceService.AdminUpsertAttendanceAsync(request.Records, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<int>.SuccessResponse(result, "Attendance records upserted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Locks all expired attendance sessions (past end time or past date) that are still in Open status.
        /// </summary>
        /// <remarks>Accessible only to users with SchoolManagers role. This is a maintenance operation that
        /// automatically locks sessions whose end time has passed on the current date, or sessions from
        /// previous dates. Locked sessions cannot be modified further.</remarks>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing the count of sessions that were locked.</returns>
        [HttpPost("maintenance/lock-expired")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LockExpiredSessions(CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceService.LockExpiredAttendanceSessionsAsync(cancellationToken);
                return Ok(ApiResponse<int>.SuccessResponse(result, "Expired attendance sessions locked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Marks all past Open sessions with no attendance records as NotTaken.
        /// </summary>
        /// <remarks>Accessible only to users with SchoolManagers role. This maintenance operation finds
        /// sessions from previous dates that are still in Open status but have no attendance records.
        /// Those sessions are marked as NotTaken and locked to prevent further modifications.</remarks>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing the count of sessions marked as NotTaken.</returns>
        [HttpPost("maintenance/mark-untaken")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkUntakenSessions(CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceService.MarkUntakenSessionsAsNotTakenAsync(cancellationToken);
                return Ok(ApiResponse<int>.SuccessResponse(result, "Untaken sessions marked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Locks expired Open sessions for a specific class or section.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Locks sessions whose end time has passed or are from
        /// previous dates. Filter by school, academic year, class, and optionally section.</remarks>
        [HttpPost("maintenance/lock-expired/class")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LockExpiredClassSessions([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, [FromQuery] string? sectionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceService.LockExpiredClassSessionsAsync(schoolId, academicYearId, classId, sectionId, cancellationToken);
                return Ok(ApiResponse<int>.SuccessResponse(result, "Expired class sessions locked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Locks a single attendance session by ID.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Only locks if the session is in Open status.</remarks>
        [HttpPost("maintenance/lock-expired/session/{attendanceSessionId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LockSingleSession(string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            try
            {
                await _attendanceService.LockSingleSessionAsync(attendanceSessionId, cancellationToken);
                return Ok(ApiResponse<string>.SuccessResponse("Session locked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Marks past Open sessions with no attendance records as NotTaken for a specific class or section.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Filter by school, academic year, class, and optionally section.</remarks>
        [HttpPost("maintenance/mark-untaken/class")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkUntakenClassSessions([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, [FromQuery] string? sectionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _attendanceService.MarkUntakenClassSessionsAsync(schoolId, academicYearId, classId, sectionId, cancellationToken);
                return Ok(ApiResponse<int>.SuccessResponse(result, "Untaken class sessions marked successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Marks a single Open session with no records as NotTaken.
        /// </summary>
        /// <remarks>Accessible to SchoolManagers. Returns 409 if the session already has attendance records.</remarks>
        [HttpPost("maintenance/mark-untaken/session/{attendanceSessionId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkSingleSessionAsNotTaken(string attendanceSessionId, CancellationToken cancellationToken = default)
        {
            try
            {
                await _attendanceService.MarkSingleSessionAsNotTakenAsync(attendanceSessionId, cancellationToken);
                return Ok(ApiResponse<string>.SuccessResponse("Session marked as NotTaken successfully."));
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
