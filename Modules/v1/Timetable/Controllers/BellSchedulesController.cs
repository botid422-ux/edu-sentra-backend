using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Dtos;
using SchoolManagement.Modules.v1.Timetable.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Timetable.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/bell-schedules")]
    [ApiController]
    [Authorize]
    public class BellScheduleController : ControllerBase
    {
        private readonly BellScheduleService _bellScheduleService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BellScheduleController(BellScheduleService bellScheduleService, UserManager<ApplicationUser> userManager)
        {
            _bellScheduleService = bellScheduleService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves the list of bell schedule days for a specified school and academic year.
        /// </summary>
        /// <remarks>This endpoint is accessible to users with SchoolReader, Teacher, Student, or Guardian
        /// roles. The response includes all bell schedule days for the specified school and academic year.</remarks>
        /// <param name="schoolId">The unique identifier of the school for which to fetch bell schedule days. Cannot be null or empty.</param>
        /// <param name="academicYearId">The unique identifier of the academic year associated with the bell schedules. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing an <see cref="ApiResponse{T}"/> with a list of <see
        /// cref="BellScheduleDayDto"/> objects if successful. Returns appropriate error responses for conflict,
        /// forbidden access, not found, validation errors, or unexpected failures.</returns>
        [HttpGet("days")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<BellScheduleDayDto>>), StatusCodes.Status200OK)]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        public async Task<IActionResult> GetDaySchedules([FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _bellScheduleService.GetDaySchedulesAsync(user, academicYearId, cancellationToken);
                return Ok(ApiResponse<List<BellScheduleDayDto>>.SuccessResponse(result, "Bell schedules fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("days/{bellScheduleDayId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        public async Task<IActionResult> GetDayScheduleById(string bellScheduleDayId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bellScheduleService.GetDayScheduleByIdAsync(bellScheduleDayId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Bell schedule day fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates or updates a bell schedule day for the current school based on the provided details.
        /// </summary>
        /// <remarks>Only users with the SchoolManagers role are authorized to access this endpoint. The
        /// operation will fail if the input data is invalid, the resource is not found, or if there is a conflict with
        /// existing data.</remarks>
        /// <param name="request">The data transfer object containing the details of the bell schedule day to create or update. Cannot be
        /// null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the operation. Returns a success response with the saved bell
        /// schedule day on success, or an error response if the operation fails.</returns>
        [HttpPost("days")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]        
        [ProducesResponseType(typeof(ApiResponse<BellScheduleDayDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpsertDaySchedule([FromBody] BellScheduleDayUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _bellScheduleService.UpsertDayScheduleAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<BellScheduleDayDto>.SuccessResponse(result, "Bell schedule day saved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpDelete("days/{bellScheduleDayId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        public async Task<IActionResult> DeleteDaySchedule(string bellScheduleDayId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _bellScheduleService.DeleteDayScheduleAsync(bellScheduleDayId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(true, "Bell schedule day deleted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Adds a new bell schedule slot for the current school.   
        /// </summary>
        /// <remarks>This action is restricted to users with the SchoolManagers role. The response
        /// includes details about the newly added bell schedule slot on success. Possible error responses include 400
        /// for validation errors, 403 for forbidden access, 404 if a related resource is not found, 409 for conflicts,
        /// and 500 for unexpected errors.</remarks>
        /// <param name="request">The details of the bell schedule slot to add. Must not be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the operation. Returns a 200 OK response with the created bell
        /// schedule slot if successful; otherwise, returns an error response indicating the reason for failure.</returns>
        [HttpPost("slots")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<BellScheduleSlotDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> AddSlot([FromBody] BellScheduleSlotUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _bellScheduleService.AddSlotAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<BellScheduleSlotDto>.SuccessResponse(result, "Bell schedule slot added successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPut("slots/{bellScheduleSlotId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        public async Task<IActionResult> UpdateSlot(string bellScheduleSlotId, [FromBody] BellScheduleSlotUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _bellScheduleService.UpdateSlotAsync(bellScheduleSlotId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Bell schedule slot updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpDelete("slots/{bellScheduleSlotId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        public async Task<IActionResult> DeleteSlot(string bellScheduleSlotId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _bellScheduleService.DeleteSlotAsync(bellScheduleSlotId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(true, "Bell schedule slot deleted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //============================================================================================================================================\\
        [HttpGet("days/{bellScheduleDayId}/slots")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        public async Task<IActionResult> GetSlotsByDay(string bellScheduleDayId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bellScheduleService.GetSlotsByDayAsync(bellScheduleDayId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Bell schedule slots fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //============================================================================================================================================\\
        [HttpGet("days/{bellScheduleDayId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> ValidateDayOwnership(string bellScheduleDayId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bellScheduleService.ValidateDayOwnershipAsync(schoolId, bellScheduleDayId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Bell schedule day ownership validated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //============================================================================================================================================\\
        [HttpGet("slots/{bellScheduleSlotId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> ValidateSlotOwnership(string bellScheduleSlotId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bellScheduleService.ValidateSlotOwnershipAsync(schoolId, bellScheduleSlotId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Bell schedule slot ownership validated successfully."));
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
