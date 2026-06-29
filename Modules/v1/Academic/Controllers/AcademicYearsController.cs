using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Academic.Controllers
{
    [Route("api/v{version:apiVersion}/academic-years")]
    [Authorize(Roles = RoleNames.SchoolReaders)]
    public class AcademicYearController : BaseController
    {
        private readonly AcademicYearService _academicYearService;

        public AcademicYearController(AcademicYearService academicYearService, UserManager<ApplicationUser> userManager)
            : base(userManager)
        {
            _academicYearService = academicYearService;
        }

        /// <summary>
        /// Retrieves all academic years associated with the specified school.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of academic years for the school.</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<AcademicYearDtos>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.GetAllAsync(schoolId, cancellationToken);
            return Ok(result, "Academic years fetched successfully.");
        }

        /// <summary>
        /// Retrieves the details of an academic year by its unique identifier.
        /// </summary>
        /// <param name="academicYearId">The unique identifier of the academic year.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The academic year details.</returns>
        [HttpGet("{academicYearId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.GetByIdAsync(academicYearId, cancellationToken);
            return Ok(result, "Academic year fetched successfully.");
        }

        /// <summary>
        /// Creates a new academic year for the specified school.
        /// </summary>
        /// <param name="schoolId">The school to create the academic year for.</param>
        /// <param name="request">The academic year creation data.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The created academic year details.</returns>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromQuery] string schoolId, [FromBody] AcademicYearUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.CreateAsync(schoolId, request, cancellationToken);
            return CreatedResponse(result, "Academic year created successfully.");
        }

        /// <summary>
        /// Updates the details of an existing academic year.
        /// </summary>
        /// <param name="academicYearId">The ID of the academic year to update.</param>
        /// <param name="request">The updated academic year data.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The updated academic year details.</returns>
        [HttpPut("{academicYearId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string academicYearId, [FromBody] AcademicYearUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.UpdateAsync(academicYearId, request, cancellationToken);
            return Ok(result, "Academic year updated successfully.");
        }

        /// <summary>
        /// Publishes the specified academic year, making it active.
        /// </summary>
        /// <param name="academicYearId">The ID of the academic year to publish.</param>
        /// <param name="publishedByUserId">The user performing the publish action.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The published academic year details.</returns>
        [HttpPost("{academicYearId}/publish")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Publish(string academicYearId, [FromQuery] string publishedByUserId, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.PublishAsync(academicYearId, publishedByUserId, cancellationToken);
            return Ok(result, "Academic year published successfully.");
        }

        /// <summary>
        /// Closes the specified academic year, ending its active status.
        /// </summary>
        /// <param name="academicYearId">The ID of the academic year to close.</param>
        /// <param name="closedByUserId">The user performing the close action.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The closed academic year details.</returns>
        [HttpPost("{academicYearId}/close")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Close(string academicYearId, [FromQuery] string closedByUserId, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.CloseAsync(academicYearId, closedByUserId, cancellationToken);
            return Ok(result, "Academic year closed successfully.");
        }

        /// <summary>
        /// Copies academic year data from a specified previous academic year to create a new one.
        /// </summary>
        /// <param name="schoolId">The school to copy data for.</param>
        /// <param name="sourceAcademicYearId">The source academic year to copy from.</param>
        /// <param name="request">The new academic year data.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The newly created academic year with copied data.</returns>
        [HttpPost("copy-from-previous")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CopyFromPrevious([FromQuery] string schoolId, [FromQuery] string sourceAcademicYearId, [FromBody] AcademicYearUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.CopyFromPreviousYearAsync(schoolId, sourceAcademicYearId, request, cancellationToken);
            return Ok(result, "Academic year copied successfully.");
        }

        /// <summary>
        /// Retrieves the currently active academic year for the specified school.
        /// </summary>
        /// <param name="schoolId">The school to get the active academic year for.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The active academic year if found.</returns>
        [HttpGet("active")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActive([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.GetActiveAcademicYearAsync(schoolId, cancellationToken);
            return Ok(result, "Active academic year fetched successfully.");
        }

        /// <summary>
        /// Validates whether the specified academic year belongs to the given school.
        /// </summary>
        /// <param name="academicYearId">The ID of the academic year to validate.</param>
        /// <param name="schoolId">The school to check ownership against.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>True if the academic year belongs to the school.</returns>
        [HttpGet("{academicYearId}/validate-ownership")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string academicYearId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _academicYearService.ValidateAcademicYearOwnershipAsync(schoolId, academicYearId, cancellationToken);
            return Ok(result, "Academic year ownership validated successfully.");
        }
    }
}
