using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Academic.Controllers
{
    [Route("api/v{version:apiVersion}/holidays")]
    [Authorize]
    public class HolidayController : BaseController
    {
        private readonly HolidayService _holidayService;

        public HolidayController(HolidayService holidayService, UserManager<ApplicationUser> userManager)
            : base(userManager)
        {
            _holidayService = holidayService;
        }

        /// <summary>
        /// Retrieves a list of holidays for a given school, optionally filtered by academic year and date range.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">Optional filter by academic year.</param>
        /// <param name="fromDate">Optional start date filter.</param>
        /// <param name="toDate">Optional end date filter.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of holidays sorted by start date.</returns>
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<HolidayDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] string schoolId, [FromQuery] string? academicYearId = null, [FromQuery] DateOnly? fromDate = null, [FromQuery] DateOnly? toDate = null, CancellationToken cancellationToken = default)
        {
            var result = await _holidayService.GetBySchoolAsync(schoolId, academicYearId, fromDate, toDate, cancellationToken);
            return Ok(result, "Holidays fetched successfully.");
        }

        /// <summary>
        /// Retrieves a single holiday by its unique identifier.
        /// </summary>
        /// <param name="holidayId">The unique identifier of the holiday.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The holiday details.</returns>
        [HttpGet("{holidayId}")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<HolidayDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string holidayId, CancellationToken cancellationToken = default)
        {
            var result = await _holidayService.GetByIdAsync(holidayId, cancellationToken);
            return Ok(result, "Holiday fetched successfully.");
        }

        /// <summary>
        /// Creates a new holiday for a school.
        /// </summary>
        /// <param name="request">The holiday details including title, date range, and description.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The created holiday details.</returns>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<HolidayDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] HolidayUpsertDto request, CancellationToken cancellationToken = default)
        {
            var user = await RequireCurrentUserAsync();
            var result = await _holidayService.CreateAsync(request, user.Id, cancellationToken);
            return CreatedResponse(result, "Holiday created successfully.");
        }

        /// <summary>
        /// Updates an existing holiday.
        /// </summary>
        /// <param name="holidayId">The ID of the holiday to update.</param>
        /// <param name="request">The updated holiday details.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The updated holiday details.</returns>
        [HttpPut("{holidayId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<HolidayDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string holidayId, [FromBody] HolidayUpsertDto request, CancellationToken cancellationToken = default)
        {
            var user = await RequireCurrentUserAsync();
            var result = await _holidayService.UpdateAsync(holidayId, request, user.Id, cancellationToken);
            return Ok(result, "Holiday updated successfully.");
        }

        /// <summary>
        /// Deactivates (soft-deletes) a holiday by setting its IsActive flag to false.
        /// </summary>
        /// <param name="holidayId">The ID of the holiday to delete.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A success response if the holiday was deactivated.</returns>
        [HttpDelete("{holidayId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string holidayId, CancellationToken cancellationToken = default)
        {
            var user = await RequireCurrentUserAsync();
            await _holidayService.DeleteAsync(holidayId, user.Id, cancellationToken);
            return SuccessResponse("Holiday deleted successfully.");
        }

        /// <summary>
        /// Validates whether a holiday belongs to the specified school.
        /// </summary>
        /// <param name="holidayId">The ID of the holiday to validate.</param>
        /// <param name="schoolId">The school to check ownership against.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>True if the holiday belongs to the school.</returns>
        [HttpGet("{holidayId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string holidayId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _holidayService.ValidateHolidayOwnershipAsync(schoolId, holidayId, cancellationToken);
            return Ok(result, "Holiday ownership validated successfully.");
        }

        /// <summary>
        /// Checks whether a specific date is a holiday for the given school.
        /// </summary>
        /// <param name="schoolId">The school to check.</param>
        /// <param name="date">The date to check (format: yyyy-MM-dd).</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>An object indicating whether the date is a holiday, with optional title and description.</returns>
        [HttpGet("is-holiday")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<HolidayIsHolidayResultDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> IsHoliday([FromQuery] string schoolId, [FromQuery] DateOnly date, CancellationToken cancellationToken = default)
        {
            var result = await _holidayService.IsHolidayAsync(schoolId, date, cancellationToken);
            return Ok(result, "Holiday check completed.");
        }
    }
}
