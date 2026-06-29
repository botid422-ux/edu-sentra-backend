using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Schools.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/school-registration")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly SchoolRegistrationService _schoolRegistrationService;

        public RegistrationController(SchoolRegistrationService schoolRegistrationService)
        {
            _schoolRegistrationService = schoolRegistrationService;
        }
        //============================================================================================================================================\\


        /// <summary>
        /// Initiates the registration process for a new school using the provided registration details.
        /// </summary>
        /// <remarks>This endpoint starts the school registration workflow. The registration remains
        /// pending until the school's email is verified and a SuperAdmin approves the registration. Each school must
        /// provide a unique phone number and email address.</remarks>
        /// <param name="request">The registration information for the school, including required contact details such as phone number and
        /// email address.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests. The default value is None.</param>
        /// <returns>An IActionResult containing the result of the registration initiation. Returns a success response if the
        /// registration request is accepted, or an error response if a conflict, validation error, forbidden action, or
        /// other exception occurs.</returns>
        [HttpPost("start")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> StartRegistration([FromForm] CreateSchoolRegistrationRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _schoolRegistrationService.StartRegistrationAsync(request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Request Completed, Please, Proceed to Verify your Email."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\


        /// <summary>
        /// Verifies a school's email address using a one-time password (OTP) provided by the user.
        /// </summary>
        /// <remarks>This endpoint is typically called after a school registration request to confirm the
        /// email address. The verification process requires a valid OTP code sent to the specified email address.
        /// Appropriate error responses are returned for invalid, expired, or already used OTP codes, as well as for
        /// permission or validation failures.</remarks>
        /// <param name="request">The request containing the email address to verify and the OTP code to validate. Cannot be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing a success response if the email is verified, or an error response if
        /// verification fails.</returns>
        [HttpPost("verify-email")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailOtpRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var message = await _schoolRegistrationService.VerifyEmailAsync(request.Email, request.OtpCode, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(null, message));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Otp not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }

        }
        //============================================================================================================================================\\


        /// <summary>
        /// Resends a one-time password (OTP) to the specified email address for school registration verification.
        /// </summary>
        /// <remarks>This endpoint is used during the school registration process to resend the
        /// verification OTP to the provided email address. The operation may fail if the email is not found, if there
        /// is a conflict, or if the request is invalid.</remarks>
        /// <param name="request">The request containing the email address to which the OTP should be resent. Cannot be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the resend operation. Returns a success response if the OTP is
        /// resent successfully, or an error response if the operation fails.</returns>
        [HttpPost("resend-otp")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ResendOtp([FromBody] ResendEmailOtpRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var message = await _schoolRegistrationService.ResendEmailOtpAsync(request.Email, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(null, message));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Email not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }

        }
        //============================================================================================================================================\\



        /// <summary>
        /// Retrieves the registration status of a school administrator based on the provided phone number.
        /// </summary>
        /// <remarks>Returns HTTP 200 with the registration status on success. Returns HTTP 404 if the
        /// school is not found, 403 if access is forbidden, 409 if a conflict occurs, or 400 if validation fails.
        /// Returns HTTP 500 for unexpected errors.</remarks>
        /// <param name="adminPhoneNumber">The phone number of the school administrator whose registration status is to be retrieved. Cannot be null or
        /// empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the registration status if found; otherwise, an appropriate error response.</returns>
        [HttpGet("{schoolId}/status")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRegistrationStatus(string  adminPhoneNumber, CancellationToken cancellationToken = default)
        {
            try
            {
                var status = await _schoolRegistrationService.GetRegistrationStatusAsync(adminPhoneNumber, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(status, "Registration status retrieved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "School not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }


        }



        //============================================================================================================================================\\








    }
}
