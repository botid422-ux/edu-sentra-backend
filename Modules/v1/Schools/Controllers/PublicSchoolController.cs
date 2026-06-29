using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Schools.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/public")]
    [ApiController]
    public class PublicSchoolController : ControllerBase
    {
        private readonly SchoolService _publicSchoolService;

        public PublicSchoolController(SchoolService publicSchoolService)
        {
            _publicSchoolService = publicSchoolService;
        }

        /// <summary>
        /// Retrieves a list of active schools for public registration,
        /// with optional filters (search, country, state, city) and pagination.
        /// </summary>
        /// <remarks>This endpoint is accessible without authentication for the registration flow.
        /// Returns all active schools matching the filter criteria.</remarks>
        /// <param name="query">Search/filter criteria including search text, country, state, city, and pagination.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of active schools for student registration.</returns>
        [HttpGet("schools")]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<ActiveSchoolForStudentRegistrationDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveSchools([FromQuery] SchoolListQueryDto query, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _publicSchoolService.GetActiveSchoolsForRegistrationAsync(query, cancellationToken);
                return Ok(ApiResponse<List<ActiveSchoolForStudentRegistrationDto>>.SuccessResponse(result, "Active schools fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        /// <summary>
        /// Retrieves the public details of a school by its public identifier.
        /// </summary>
        /// <remarks>Used by the registration UI to show school information before a user registers.
        /// Only active schools are returned.</remarks>
        /// <param name="schoolPublicId">The public identifier of the school.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The school details including name, address, contact info, and grade range.</returns>
        [HttpGet("schools/{schoolPublicId}")]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SchoolDetailDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSchoolByPublicId(string schoolPublicId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _publicSchoolService.GetByPublicIdAsync(schoolPublicId, cancellationToken);
                return Ok(ApiResponse<SchoolDetailDto>.SuccessResponse(result, "School details fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        /// <summary>
        /// Retrieves a directory/list of schools for browsing, with search and pagination.
        /// </summary>
        /// <remarks>This is a public listing endpoint. Returns a list of active schools
        /// with basic information such as name, code, phone, email, city, and status.</remarks>
        /// <param name="query">Search/filter criteria with pagination.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of schools with basic info for directory browsing.</returns>
        [HttpGet("school-directory")]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<SchoolListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSchoolDirectory([FromQuery] SchoolListQueryDto query, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _publicSchoolService.GetSchoolsAsync(query, cancellationToken);
                return Ok(ApiResponse<List<SchoolListItemDto>>.SuccessResponse(result, "School directory fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
    }
}
