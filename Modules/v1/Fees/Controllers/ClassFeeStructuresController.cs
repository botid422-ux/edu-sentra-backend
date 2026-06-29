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
    [Route("api/v{version:apiVersion}/class-fee-structures")]
    [ApiController]
    [Authorize]
    public class ClassFeeStructureController : ControllerBase
    {
        private readonly ClassFeeStructureService _classFeeStructureService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ClassFeeStructureController(ClassFeeStructureService classFeeStructureService, UserManager<ApplicationUser> userManager)
        {
            _classFeeStructureService = classFeeStructureService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets the fee structure for a class within an academic year. Accessible to SchoolReaders and Teachers.
        /// Returns null if no fee structure has been configured for the specified class and year.
        /// </summary>
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        [ProducesResponseType(typeof(ApiResponse<ClassFeeStructureDto?>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByClass([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _classFeeStructureService.GetByClassAsync(schoolId, academicYearId, classId, cancellationToken);
                return Ok(ApiResponse<ClassFeeStructureDto?>.SuccessResponse(result, "Class fee structure fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates or updates the fee structure for a class within an academic year.
        /// Replaces all existing fee items with the provided ones. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<ClassFeeStructureDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Upsert([FromBody] ClassFeeStructureUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _classFeeStructureService.UpsertAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<ClassFeeStructureDto>.SuccessResponse(result, "Class fee structure saved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Soft-deletes a class fee structure. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school deletes are blocked via JWT school context validation.
        /// </summary>
        [HttpDelete("{classFeeStructureId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string classFeeStructureId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                await _classFeeStructureService.DeleteAsync(classFeeStructureId, schoolId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(true, "Class fee structure deleted successfully."));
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
