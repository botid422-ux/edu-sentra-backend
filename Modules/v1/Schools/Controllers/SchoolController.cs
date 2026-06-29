using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Schools.Services;
using System.ComponentModel.DataAnnotations;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;

namespace SchoolManagement.Modules.v1.Schools.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/schools")]
    [ApiController]   
    [Authorize]
    public class SchoolController : ControllerBase
    {

        private readonly SchoolService _schoolService;
        public SchoolController(SchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        /// <summary>
        /// Retrieves a list of schools based on the specified query parameters.
        /// </summary>
        /// <remarks>This endpoint is accessible only to users with the SuperAdmin role. The response
        /// includes filtering and pagination as specified in the query parameters.</remarks>
        /// <param name="query">The query parameters used to filter and paginate the list of schools.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the list of schools that match the query parameters. Returns an appropriate
        /// error response if the request fails.</returns>
        [HttpGet]
        [Authorize(Roles = RoleNames.SuperAdmin)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<SchoolListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSchools([FromQuery] SchoolListQueryDto query, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _schoolService.GetSchoolsAsync(query, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Schools fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        /// <summary>
        /// Retrieves the details of a school by its unique identifier.
        /// </summary>
        /// <remarks>Requires the caller to have the SchoolReaders role. Returns HTTP 200 with school
        /// details on success, or an error response with the appropriate status code if the school is not found, access
        /// is forbidden, a conflict occurs, or validation fails.</remarks>
        /// <param name="schoolId">The unique identifier of the school to retrieve. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing an ApiResponse with the school details if found; otherwise, an appropriate error
        /// response.</returns>
        [HttpGet("{schoolId}")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SchoolDetailDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _schoolService.GetByIdAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School detail fetched successfully."));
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
        /// <remarks>This endpoint is accessible without authentication. Returns HTTP 404 if the school is
        /// not found, 403 if access is forbidden, 409 if a conflict occurs, or 400 if validation fails.</remarks>
        /// <param name="schoolPublicId">The unique public identifier of the school to retrieve.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the school's public details if found; otherwise, an appropriate error response.</returns>
        [AllowAnonymous]
        [HttpGet("public/{schoolPublicId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SchoolDetailDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByPublicId(string schoolPublicId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _schoolService.GetByPublicIdAsync(schoolPublicId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School detail fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        /// <summary>
        /// Updates the profile information for the specified school.
        /// </summary>
        /// <remarks>This endpoint is restricted to users with the SchoolManagers role. The request must
        /// include valid profile data for the specified school. Appropriate error responses are returned for conflicts,
        /// validation failures, permission issues, or if the school is not found.</remarks>
        /// <param name="schoolId">The unique identifier of the school whose profile is to be updated.</param>
        /// <param name="request">An object containing the updated profile information for the school.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the updated school profile details if the update is successful; otherwise, an
        /// error response describing the failure.</returns>
        [HttpPut("{schoolId}/profile")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SchoolDetailDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProfile(string schoolId, [FromBody] UpdateSchoolProfileRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var actorUserId = User.FindFirst("uid")?.Value ?? User.FindFirst("sub")?.Value ?? string.Empty;
                var result = await _schoolService.UpdateProfileAsync(schoolId, request, actorUserId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School profile updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        

        /// <summary>
        /// Retrieves the settings for the specified school.        
        /// </summary>
        /// <remarks>This endpoint requires the caller to have the SchoolReaders role. Returns HTTP 404 if
        /// the school is not found, 403 if access is forbidden, 409 if a conflict occurs, or 400 if validation
        /// fails.</remarks>
        /// <param name="schoolId">The unique identifier of the school whose settings are to be retrieved. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the school settings if found; otherwise, an appropriate error response.</returns>
        [HttpGet("{schoolId}/settings")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SchoolSettingsDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSettings(string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _schoolService.GetSettingsAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School settings fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }



        /// <summary>
        /// Updates the settings for a specified school.
        /// </summary>
        /// <remarks>This endpoint is restricted to users with the SchoolManagers role. The operation may
        /// fail if the school does not exist, the user lacks permission, or if the input data is invalid.</remarks>
        /// <param name="schoolId">The unique identifier of the school whose settings are to be updated.</param>
        /// <param name="request">An object containing the new settings to apply to the school.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>An IActionResult indicating the result of the update operation. Returns a success response if the settings
        /// are updated; otherwise, returns an error response describing the failure.</returns>
        [HttpPut("{schoolId}/settings")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SchoolSettingsDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateSettings(string schoolId, [FromBody] UpdateSchoolSettingsRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var actorUserId = User.FindFirst("uid")?.Value ?? User.FindFirst("sub")?.Value ?? string.Empty;
                var result = await _schoolService.UpdateSettingsAsync(schoolId, request, actorUserId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School settings updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        /// <summary>
        /// Validates whether the current user has ownership or access rights to the specified school.  
        /// </summary>
        /// <remarks>This endpoint is accessible only to users with the SchoolReaders role. The response
        /// indicates whether the user has the necessary permissions for the specified school.</remarks>
        /// <param name="schoolId">The unique identifier of the school to validate ownership for. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the ownership validation. Returns a success response if ownership
        /// is validated; otherwise, returns an appropriate error response.</returns>
        [HttpGet("{schoolId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<bool>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateSchoolOwnership(string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _schoolService.ValidateSchoolOwnershipAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School ownership validated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        /// <summary>
        /// Retrieves a list of active schools available for student registration based on the specified query
        /// parameters.
        /// </summary>
        /// <param name="query">The query parameters used to filter and paginate the list of active schools.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the list of active schools that are open for student registration. Returns
        /// appropriate error responses if the request fails.</returns>
        [AllowAnonymous]
        [HttpGet("active-school-list")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<ActiveSchoolForStudentRegistrationDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveSchoolsForStudentRegistration([FromQuery] SchoolListQueryDto query, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _schoolService.GetActiveSchoolsForRegistrationAsync(query, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Active schools fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }



    }
}
