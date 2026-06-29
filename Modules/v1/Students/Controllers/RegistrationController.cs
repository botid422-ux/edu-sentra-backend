using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Services;
using SchoolManagement.Modules.v1.Students.Models.Dtos;
using SchoolManagement.Modules.v1.Students.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Students.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/registration")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
     
        private readonly StudentService _studentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RegistrationController(StudentService studentService, UserManager<ApplicationUser> userManager)
        {
            
            _studentService = studentService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\

        /// <summary>
        /// Submits a new student registration application to the system using public access.
        /// </summary>
        /// <remarks>This endpoint is accessible without authentication and is intended for public student
        /// registration. The registration request is processed asynchronously, and appropriate HTTP status codes are
        /// returned for validation, conflict, permission, or unexpected errors.</remarks>
        /// <param name="request">The student registration details to be submitted. Must not be null.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>An IActionResult containing the result of the registration operation. Returns a success response if the
        /// application is submitted successfully, or an error response if the operation fails.</returns>

        [AllowAnonymous]
        [HttpPost("public/student")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<StudentOperationResultDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> OpenRegisterStudent([FromBody] OpenStudentRegistrationRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _studentService.OpenRegisterStudentAsync(request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Student application submitted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //============================================================================================================================================\\

        /// <summary>
        /// Creates a new student record as a school administrator.
        /// </summary>
        /// <remarks>This endpoint is restricted to users with the 'schooladmin' role. The response
        /// includes detailed error information for conflict, forbidden, not found, and validation failures.</remarks>
        /// <param name="request">The details of the student to create, provided by the school administrator. Must not be null.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>An IActionResult containing an ApiResponse with the result of the student creation operation. Returns status
        /// code 200 (OK) if successful, or an appropriate error response if the operation fails.</returns>
        [Authorize(Roles = "schooladmin")]       
        [HttpPost("school-admin/student")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<StudentOperationResultDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateStudentBySchoolAdmin([FromBody] SchoolAdminCreateStudentRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _studentService.CreateStudentBySchoolAdminAsync(user?.Id, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Student created successfully."));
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
