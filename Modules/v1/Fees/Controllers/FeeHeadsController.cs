using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Infrastructure.Services.Jwt;
using SchoolManagement.Modules.v1.Fees.Models.Dtos;
using SchoolManagement.Modules.v1.Fees.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Fees.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/fee-heads")]
    [ApiController]
    [Authorize]
    public class FeeHeadController : ControllerBase
    {
        private readonly FeeHeadService _feeHeadService;
        private readonly UserManager<ApplicationUser> _userManager;

        public FeeHeadController(FeeHeadService feeHeadService, UserManager<ApplicationUser> userManager)
        {
            _feeHeadService = feeHeadService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all fee heads for a school. Accessible to SchoolReaders and Teachers.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        [ProducesResponseType(typeof(ApiResponse<List<FeeHeadDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBySchool([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _feeHeadService.GetBySchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<List<FeeHeadDto>>.SuccessResponse(result, "Fee heads fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets a single fee head by ID. Accessible to SchoolReaders and Teachers.
        /// </summary>
        [HttpGet("{feeHeadId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        [ProducesResponseType(typeof(ApiResponse<FeeHeadDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string feeHeadId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _feeHeadService.GetByIdAsync(feeHeadId, cancellationToken);
                return Ok(ApiResponse<FeeHeadDto>.SuccessResponse(result, "Fee head fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new fee head. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<FeeHeadDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] FeeHeadUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _feeHeadService.CreateAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<FeeHeadDto>.SuccessResponse(result, "Fee head created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates a fee head. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school updates are blocked via JWT school context validation.
        /// </summary>
        [HttpPut("{feeHeadId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<FeeHeadDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string feeHeadId, [FromBody] FeeHeadUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _feeHeadService.UpdateAsync(feeHeadId, schoolId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<FeeHeadDto>.SuccessResponse(result, "Fee head updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Soft-deletes a fee head. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school deletes are blocked via JWT school context validation.
        /// </summary>
        [HttpDelete("{feeHeadId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string feeHeadId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                await _feeHeadService.DeleteAsync(feeHeadId, schoolId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(true, "Fee head deleted successfully."));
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
