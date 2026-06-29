using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Dtos;
using SchoolManagement.Modules.v1.Timetable.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Timetable.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/timetables")]
    [ApiController]
    [Authorize]
    public class TimetableController : ControllerBase
    {
        private readonly TimetableService _timetableService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TimetableController(TimetableService timetableService, UserManager<ApplicationUser> userManager)
        {
            _timetableService = timetableService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves the weekly timetable for a specific section (class division), sorted by weekday then slot order.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">The unique identifier of the academic year.</param>
        /// <param name="sectionId">The unique identifier of the section.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>A list of timetable entries for the section, each with weekday, bell schedule slot, subject and teacher IDs.</returns>
        [HttpGet("section")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<WeeklyTimetableEntryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSectionTimetable([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _timetableService.GetSectionTimetableAsync(schoolId, academicYearId, sectionId, cancellationToken);
                return Ok(ApiResponse<List<WeeklyTimetableEntryDto>>.SuccessResponse(result, "Section timetable fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves the weekly timetable for a specific teacher, sorted by weekday then slot order.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">The unique identifier of the academic year.</param>
        /// <param name="teacherId">The unique identifier of the teacher.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>A list of timetable entries for the teacher, each with weekday, bell schedule slot, section and subject IDs.</returns>
        [HttpGet("teacher")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.HeadTeacher)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<WeeklyTimetableEntryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeacherTimetable([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string teacherId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _timetableService.GetTeacherTimetableAsync(schoolId, academicYearId, teacherId, cancellationToken);
                return Ok(ApiResponse<List<WeeklyTimetableEntryDto>>.SuccessResponse(result, "Teacher timetable fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves the master timetable organized class-wise, each with period-wise merged data.
        /// </summary>
        /// <remarks>Classes without sections get a single default entry; classes with sections list each separately.
        /// Inside each section, periods are ordered by slot. For each teaching period, entries across all
        /// weekdays are merged by teacher+subject; empty teaching periods show '+'. Non-teaching slots
        /// (Assembly, Break, Lunch) display their label.</remarks>
        /// <param name="academicYearId">The unique identifier of the academic year to fetch the timetable for.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing a MasterTimetableDto with class-wise, period-wise data.</returns>
        [HttpGet("master")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<MasterTimetableDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMasterTimetable([FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _timetableService.GetMasterTimetableAsync(user, academicYearId, cancellationToken);
                return Ok(ApiResponse<MasterTimetableDto>.SuccessResponse(result, "Master timetable fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves a single timetable entry by its ID.
        /// </summary>
        /// <param name="weeklyTimetableEntryId">The unique identifier of the timetable entry.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>The timetable entry details including weekday, slot, subject and teacher IDs.</returns>
        [HttpGet("{weeklyTimetableEntryId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<WeeklyTimetableEntryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetEntryById(string weeklyTimetableEntryId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _timetableService.GetEntryByIdAsync(weeklyTimetableEntryId, cancellationToken);
                return Ok(ApiResponse<WeeklyTimetableEntryDto>.SuccessResponse(result, "Timetable entry fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new weekly timetable entry.
        /// </summary>
        /// <remarks>This action is restricted to users with the SchoolManagers role. The endpoint checks for
        /// conflicts — a section can have only one entry per day+slot, and a teacher cannot be double-booked
        /// in the same day+slot across different sections.</remarks>
        /// <param name="request">The details of the timetable entry to create.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The created timetable entry with its generated ID.</returns>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<WeeklyTimetableEntryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateEntry([FromBody] WeeklyTimetableEntryUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _timetableService.CreateEntryAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<WeeklyTimetableEntryDto>.SuccessResponse(result, "Timetable entry created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new weekly timetable entry directly for a class (only allowed when the class has no sections).
        /// </summary>
        /// <remarks>If the class has any active sections, the request is rejected — use the section-level create endpoint instead.
        /// If the class has no sections, a default section is auto-created and the timetable entry is assigned to it.
        /// All standard conflict checks (section day+slot uniqueness, teacher double-booking) apply.</remarks>
        /// <param name="request">The details of the timetable entry including AcademicClassId instead of SectionId.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>The created timetable entry with its generated ID.</returns>
        [HttpPost("class")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<WeeklyTimetableEntryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateClassEntry([FromBody] ClassTimetableEntryUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _timetableService.CreateClassTimetableEntryAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<WeeklyTimetableEntryDto>.SuccessResponse(result, "Class timetable entry created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates an existing timetable entry.
        /// </summary>
        /// <remarks>Validates the modified entry against conflicts, excluding the entry being updated from conflict checks.
        /// Restricted to SchoolManagers.</remarks>
        /// <param name="weeklyTimetableEntryId">The ID of the entry to update.</param>
        /// <param name="request">The updated timetable entry details.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>The updated timetable entry.</returns>
        [HttpPut("{weeklyTimetableEntryId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<WeeklyTimetableEntryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateEntry(string weeklyTimetableEntryId, [FromBody] WeeklyTimetableEntryUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _timetableService.UpdateEntryAsync(weeklyTimetableEntryId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<WeeklyTimetableEntryDto>.SuccessResponse(result, "Timetable entry updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Soft-deletes a timetable entry by its ID.
        /// </summary>
        /// <param name="weeklyTimetableEntryId">The ID of the entry to delete.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>Success status indicating the entry was deleted.</returns>
        [HttpDelete("{weeklyTimetableEntryId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteEntry(string weeklyTimetableEntryId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _timetableService.DeleteEntryAsync(weeklyTimetableEntryId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(true, "Timetable entry deleted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Assigns a teacher and subject to a specific section for a single bell schedule slot across multiple weekdays.
        /// </summary>
        /// <remarks>This action is restricted to SchoolManagers. Provide a bell schedule slot ID from any day as the
        /// template — the same slot order is resolved for each selected weekday. Existing entries for the same
        /// section+slot on selected weekdays are updated; others remain untouched. Teacher double-booking across
        /// different sections for the same slot on any selected weekday is prevented.</remarks>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">The unique identifier of the academic year.</param>
        /// <param name="sectionId">The unique identifier of the section to assign.</param>
        /// <param name="request">The assignment details including the bell schedule slot, subject, teacher, and target weekdays.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>The full updated section timetable as a list of WeeklyTimetableEntryDto on success.</returns>
        /// <response code="200">Timetable entries upserted successfully.</response>
        /// <response code="400">Validation failed — required fields missing, invalid, or slot not found on one or more weekdays.</response>
        /// <response code="403">You do not have permission to perform this action.</response>
        /// <response code="404">Referenced bell schedule slot not found.</response>
        /// <response code="409">Teacher is already assigned to another section for this slot on one or more selected weekdays.</response>
        [HttpPost("bulk-upsert")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<WeeklyTimetableEntryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> BulkUpsertSectionTimetable([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string sectionId, [FromBody] BulkTimetableAssignDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _timetableService.BulkUpsertSectionTimetableAsync(schoolId, academicYearId, sectionId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<List<WeeklyTimetableEntryDto>>.SuccessResponse(result, "Section timetable updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Assigns a teacher and subject to a class (without sections) for a single bell schedule slot across multiple weekdays.
        /// </summary>
        /// <remarks>Only allowed when the class has no active sections — a default section is auto-created and the
        /// timetable entries are assigned to it. Otherwise behaves identically to the section-level bulk-upsert:
        /// the same slot order is resolved for each selected weekday; existing entries for the same section+slot
        /// on selected weekdays are updated. Teacher double-booking across different sections for the same slot
        /// on any selected weekday is prevented.</remarks>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">The unique identifier of the academic year.</param>
        /// <param name="academicClassId">The unique identifier of the class to assign.</param>
        /// <param name="request">The assignment details including the bell schedule slot, subject, teacher, and target weekdays.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>The full updated timetable as a list of WeeklyTimetableEntryDto on success.</returns>
        /// <response code="200">Timetable entries upserted successfully.</response>
        /// <response code="400">Validation failed — class has sections, required fields missing, or slot not found.</response>
        /// <response code="403">You do not have permission to perform this action.</response>
        /// <response code="404">Referenced bell schedule slot not found.</response>
        /// <response code="409">Teacher is already assigned to another section for this slot on one or more selected weekdays.</response>
        [HttpPost("bulk-upsert/class")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<WeeklyTimetableEntryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> BulkUpsertClassTimetable([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string academicClassId, [FromBody] BulkTimetableAssignDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _timetableService.BulkUpsertClassTimetableAsync(schoolId, academicYearId, academicClassId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<List<WeeklyTimetableEntryDto>>.SuccessResponse(result, "Class timetable updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Validates whether a timetable entry belongs to the specified school.
        /// </summary>
        /// <param name="weeklyTimetableEntryId">The ID of the timetable entry to validate.</param>
        /// <param name="schoolId">The school ID to check ownership against.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>True if the entry belongs to the school, false otherwise.</returns>
        [HttpGet("{weeklyTimetableEntryId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string weeklyTimetableEntryId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _timetableService.ValidateEntryOwnershipAsync(schoolId, weeklyTimetableEntryId, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(result, "Timetable ownership validated successfully."));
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
