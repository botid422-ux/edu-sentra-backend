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
    [Route("api/v{version:apiVersion}/grade-scales")]
    [Authorize(Roles = RoleNames.SchoolReaders)]
    public class GradeScaleController : BaseController
    {
        private readonly GradeScaleService _gradeScaleService;

        public GradeScaleController(GradeScaleService gradeScaleService, UserManager<ApplicationUser> userManager)
            : base(userManager)
        {
            _gradeScaleService = gradeScaleService;
        }

        /// <summary>
        /// Retrieves all grade scales for the specified school and academic year.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">The unique identifier of the academic year.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of grade scale versions with their items.</returns>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] string schoolId, [FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.GetAllAsync(schoolId, academicYearId, cancellationToken);
            return Ok(result, "Grade scales fetched successfully.");
        }

        /// <summary>
        /// Retrieves a grade scale by its unique identifier.
        /// </summary>
        /// <param name="gradeScaleId">The unique identifier of the grade scale.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The grade scale details including all items.</returns>
        [HttpGet("{gradeScaleId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string gradeScaleId, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.GetByIdAsync(gradeScaleId, cancellationToken);
            return Ok(result, "Grade scale fetched successfully.");
        }

        /// <summary>
        /// Creates a new grade scale for the specified school and academic year.
        /// </summary>
        /// <param name="schoolId">The school to create the grade scale for.</param>
        /// <param name="academicYearId">The academic year to associate with this grade scale.</param>
        /// <param name="request">The grade scale creation data including items and grade boundaries.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The created grade scale with its items.</returns>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromBody] GradeScaleUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.CreateAsync(schoolId, academicYearId, request, cancellationToken);
            return CreatedResponse(result, "Grade scale created successfully.");
        }

        /// <summary>
        /// Updates an existing grade scale.
        /// </summary>
        /// <param name="gradeScaleId">The ID of the grade scale to update.</param>
        /// <param name="request">The updated grade scale data.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The updated grade scale.</returns>
        [HttpPut("{gradeScaleId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string gradeScaleId, [FromBody] GradeScaleUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.UpdateAsync(gradeScaleId, request, cancellationToken);
            return Ok(result, "Grade scale updated successfully.");
        }

        /// <summary>
        /// Activates the specified grade scale, making it the active grading standard for the school.
        /// </summary>
        /// <param name="gradeScaleId">The ID of the grade scale to activate.</param>
        /// <param name="activatedByUserId">The user performing the activation.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The activated grade scale.</returns>
        [HttpPost("{gradeScaleId}/activate")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Activate(string gradeScaleId, [FromQuery] string activatedByUserId, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.ActivateAsync(gradeScaleId, activatedByUserId, cancellationToken);
            return Ok(result, "Grade scale activated successfully.");
        }

        /// <summary>
        /// Locks the specified grade scale to prevent further modifications.
        /// </summary>
        /// <param name="gradeScaleId">The ID of the grade scale to lock.</param>
        /// <param name="lockedByUserId">The user performing the lock.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The locked grade scale.</returns>
        [HttpPost("{gradeScaleId}/lock")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Lock(string gradeScaleId, [FromQuery] string lockedByUserId, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.LockAsync(gradeScaleId, lockedByUserId, cancellationToken);
            return Ok(result, "Grade scale locked successfully.");
        }

        /// <summary>
        /// Retrieves the currently active grade scale for the specified school and academic year.
        /// </summary>
        /// <param name="schoolId">The school to get the active grade scale for.</param>
        /// <param name="academicYearId">The academic year to filter by.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The active grade scale if found.</returns>
        [HttpGet("active")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActive([FromQuery] string schoolId, [FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.GetActiveGradeScaleAsync(schoolId, academicYearId, cancellationToken);
            return Ok(result, "Active grade scale fetched successfully.");
        }

        /// <summary>
        /// Validates whether the specified grade scale belongs to the given school.
        /// </summary>
        /// <param name="gradeScaleId">The ID of the grade scale to validate.</param>
        /// <param name="schoolId">The school to check ownership against.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>True if the grade scale belongs to the school.</returns>
        [HttpGet("{gradeScaleId}/validate-ownership")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string gradeScaleId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _gradeScaleService.ValidateGradeScaleOwnershipAsync(schoolId, gradeScaleId, cancellationToken);
            return Ok(result, "Grade scale ownership validated successfully.");
        }
    }
}
