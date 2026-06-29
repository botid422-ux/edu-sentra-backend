using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Infrastructure.Services.Jwt;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Dtos;
using SchoolManagement.Modules.v1.Teachers.Models.Enums;
using SchoolManagement.Modules.v1.Teachers.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Teachers.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/teachers")]
    [ApiController]
    [Authorize]
    public class TeacherController : ControllerBase
    {
        private readonly TeacherService _teacherService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherController(TeacherService teacherService, UserManager<ApplicationUser> userManager)
        {
            _teacherService = teacherService;
            _userManager = userManager;
        }


        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves a list of available qualification names for use in lookup scenarios.
        /// </summary>
        /// <remarks>This endpoint is accessible only to users with the SchoolReaders role. The returned
        /// list includes all defined qualifications and can be used to populate dropdowns or selection controls in
        /// client applications.</remarks>
        /// <returns>An HTTP 200 response containing an ApiResponse with a list of qualification names as strings.</returns>
        [HttpGet("qualifications-lookup")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
        public IActionResult GetQualifications()
        {
            var qualifications = Enum.GetNames(typeof(Qualification)).ToList();
            return Ok(ApiResponse<List<string>>.SuccessResponse(qualifications, "Qualifications fetched successfully."));
        }   



        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves a list of teachers associated with the specified school.
        /// </summary>
        /// <remarks>This endpoint is accessible only to users with the SchoolReaders role. The response
        /// includes a success message and the list of teachers if the operation is successful. Error responses are
        /// returned for conflict, forbidden access, not found, or validation failures.</remarks>
        /// <param name="schoolId">The unique identifier of the school for which to retrieve teachers. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the list of teachers for the specified school if found; otherwise, an
        /// appropriate error response.</returns>
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<TeacherListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBySchool([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _teacherService.GetBySchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<List<TeacherListItemDto>>.SuccessResponse(result, "Teachers fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\


        /// <summary>
        /// Retrieves the details of a teacher by their unique identifier.
        /// </summary>
        /// <remarks>Requires the caller to have either the SchoolReaders or Teacher role. Returns HTTP
        /// 200 with the teacher details if successful, or an error response with the appropriate status code if the
        /// teacher is not found, access is forbidden, a conflict occurs, or validation fails.</remarks>
        /// <param name="teacherId">The unique identifier of the teacher to retrieve. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing an ApiResponse with the teacher details if found; otherwise, an appropriate
        /// error response.</returns>
        [HttpGet("{teacherId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TeacherDto>), StatusCodes.Status200OK)]

        public async Task<IActionResult> GetById(string teacherId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _teacherService.GetByIdAsync(teacherId, cancellationToken);
                return Ok(ApiResponse<TeacherDto>.SuccessResponse(result, "Teacher fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //============================================================================================================================================\\
        /// <summary>
        /// Retrieves the profile information for the currently authenticated teacher, head teacher, or librarian.
        /// </summary>
        /// <remarks>This endpoint is accessible only to users with the Teacher, HeadTeacher, or Librarian
        /// roles. The returned profile corresponds to the currently authenticated user.</remarks>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing the teacher's profile information if successful; otherwise, an appropriate
        /// error response.</returns>
        [HttpGet("my-profile")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.HeadTeacher + "," + RoleNames.Librarian)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TeacherDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _teacherService.GetByUserAsync(user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<TeacherDto>.SuccessResponse(result, "Teacher profile fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new teacher account using the provided information. This action is restricted to users with the
        /// SchoolManagers role.
        /// </summary>
        /// <remarks>Returns HTTP 200 (OK) with the created teacher on success. Returns HTTP 400 (Bad
        /// Request) if validation fails, 403 (Forbidden) if the user lacks permission, 404 (Not Found) if a required
        /// resource is missing, 409 (Conflict) if a conflict occurs, or 500 (Internal Server Error) for unexpected
        /// errors.</remarks>
        /// <param name="request">The details of the teacher to create, provided in the request body.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing an ApiResponse with the created teacher's information if successful, or an error
        /// response if the operation fails.</returns>
        [HttpPost("~/api/v1/registration/school-admin/teacher")]       
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TeacherDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] CreateTeacherByAdminDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _teacherService.CreateAsync(user?.Id ?? string.Empty, request, cancellationToken);
                return Ok(ApiResponse<TeacherDto>.SuccessResponse(result, "Teacher created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates the status of a teacher identified by the specified teacher ID.
        /// </summary>
        /// <remarks>This action is restricted to users with the SchoolManagers role. The response
        /// includes detailed error information for conflict, forbidden, not found, and validation failures.</remarks>
        /// <param name="teacherId">The unique identifier of the teacher whose status is to be updated.</param>
        /// <param name="request">The status update details containing the new active state.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the update operation. Returns a success response if the status is
        /// updated successfully, or an error response if the operation fails.</returns>
        [HttpPut("{teacherId}/status")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TeacherDto>), StatusCodes.Status200OK)]

        public async Task<IActionResult> UpdateStatus(string teacherId, [FromBody] UpdateTeacherStatusDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _teacherService.UpdateStatusAsync(teacherId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<TeacherDto>.SuccessResponse(result, "Teacher status updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates the details of an existing teacher identified by the specified teacher ID.
        /// </summary>
        /// <remarks>
        /// This action is restricted to users with the SchoolManagers role. The endpoint allows updating both
        /// user-level information (full name, phone number, email, address, profile picture) and teacher-specific
        /// details (level, qualification, expertise subject, teaching start date, date of birth).
        /// Duplicate email or phone number across other users will result in a conflict error.
        /// </remarks>
        /// <param name="teacherId">The unique identifier of the teacher to update.</param>
        /// <param name="request">The updated teacher details.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing the updated teacher details if successful; otherwise, an appropriate error response.</returns>
        /// <response code="200">Returns the updated teacher details</response>
        /// <response code="400">Validation failed for the input data</response>
        /// <response code="403">User lacks permission to perform this action</response>
        /// <response code="404">Teacher or profile picture resource not found</response>
        /// <response code="409">Email or phone number already in use by another user</response>
        [HttpPut("{teacherId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TeacherDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateTeacherDetails(string teacherId, [FromBody] UpdateTeacherDetailsDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolId = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _teacherService.UpdateTeacherDetailsAsync(teacherId, schoolId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<TeacherDto>.SuccessResponse(result, "Teacher details updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\
        /// <summary>
        /// Deletes a teacher from the system by the specified teacher identifier.
        /// </summary>
        /// <remarks>This action is restricted to users with the SchoolManagers role. The operation may
        /// fail if the teacher does not exist, if the user lacks permission, or if there are related conflicts or
        /// validation errors.</remarks>
        /// <param name="teacherId">The unique identifier of the teacher to delete. Cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing an ApiResponse indicating the result of the delete operation. Returns a success
        /// response if the teacher is deleted; otherwise, returns an appropriate error response.</returns>
        [HttpDelete("{teacherId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string teacherId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _teacherService.DeleteTeacherAsync(teacherId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(true, "Teacher deleted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //============================================================================================================================================\\
        /// <summary>
        /// Validates whether the specified teacher belongs to the given school.
        /// </summary>
        /// <remarks>This endpoint is accessible to users with the SchoolReaders role. It returns a boolean
        /// indicating whether the teacher exists and is associated with the specified school, useful for
        /// permission checks and ownership validation in client applications.</remarks>
        /// <param name="teacherId">The unique identifier of the teacher to validate.</param>
        /// <param name="schoolId">The unique identifier of the school to check ownership against.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing a boolean indicating whether the teacher belongs to the specified school.</returns>
        [HttpGet("{teacherId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string teacherId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _teacherService.ValidateTeacherOwnershipAsync(schoolId, teacherId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher ownership validated successfully."));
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
