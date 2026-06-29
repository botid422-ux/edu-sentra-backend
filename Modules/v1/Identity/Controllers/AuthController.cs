using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Dtos;
using SchoolManagement.Modules.v1.Identity.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Identity.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }



        //=====================================================================================================================================================================||
        /// <summary>
        /// Authenticates a user with the provided credentials and returns a login response containing authentication
        /// details.    
        /// </summary>
        /// <remarks>This endpoint allows anonymous access. On successful authentication, the response
        /// includes authentication details such as tokens or user information. If authentication fails, the response
        /// provides an appropriate error message and status code.</remarks>
        /// <param name="request">The login request data containing user credentials and any additional required information.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the login operation.</param>
        /// <returns>An IActionResult containing the login response if authentication is successful; otherwise, an error response
        /// indicating the reason for failure.</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _authService.LoginAsync(request, GetIpAddress(), GetUserAgent(), cancellationToken);
                return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(response, "Login successful."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //=====================================================================================================================================================================||           
        /// <summary>
        /// Processes a role selection request for the authenticated user and returns a new authentication token
        /// reflecting the selected role.   
        /// </summary>
        /// <remarks>This endpoint is typically called after user authentication to allow the user to
        /// select an active role for the current session. The response includes a token that must be used for
        /// subsequent requests and reflects the permissions of the selected role.</remarks>
        /// <param name="request">The role selection request containing the desired role and any additional required information.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing a success response with a new authentication token if the role selection is
        /// successful; otherwise, an error response describing the failure.</returns>
        [HttpPost("select-role")]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SelectRole([FromBody] SelectRoleRequestDto request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _authService.SelectRoleAsync(request, GetIpAddress(), GetUserAgent(), cancellationToken);
                return Ok(ApiResponse<TokenResponseDto>.SuccessResponse(response, "Role selected successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }

        }


        //=====================================================================================================================================================================||
        /// <summary>
        /// Exchanges a valid refresh token for a new access token and refresh token pair.
        /// </summary>
        /// <remarks>This endpoint does not require authentication. The client must provide a valid
        /// refresh token in the request body. If the refresh token is invalid, expired, or revoked, an appropriate
        /// error response is returned.</remarks>
        /// <param name="request">The refresh token request containing the current refresh token and related authentication information.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the operation.</param>
        /// <returns>An HTTP 200 response containing a new access token and refresh token if the request is successful;
        /// otherwise, an error response indicating the reason for failure.</returns>
        [HttpPost("refresh")]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TokenResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request,CancellationToken cancellationToken)
        {
            try
            {
                var response = await _authService.RefreshTokenAsync(request, GetIpAddress(), GetUserAgent(), cancellationToken);
                return Ok(ApiResponse<TokenResponseDto>.SuccessResponse(response, "Token refreshed successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }

        }


        //=====================================================================================================================================================================||
        /// <summary>
        /// Logs out the currently authenticated user and invalidates their session or authentication token.
        /// </summary>
        /// <remarks>This endpoint requires authentication. Upon successful logout, the user's session or
        /// authentication token is invalidated, preventing further access until re-authentication.</remarks>
        /// <param name="request">The logout request data containing information required to perform the logout operation.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the logout operation.</param>
        /// <returns>An HTTP 200 response with a success message if the logout is successful; otherwise, an appropriate error
        /// response.</returns>
        [HttpPost("logout")]
        [Authorize]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout([FromBody] LogoutRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                await _authService.LogoutAsync(request, GetIpAddress(), cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(null, "Logged out successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }

        }

        //=====================================================================================================================================================================||
        /// <summary>
        /// Initiates the forgot password process for a user by sending a password reset request based on the provided
        /// information.
        /// </summary>
        /// <remarks>This endpoint does not reset the password directly. It initiates the process,
        /// typically by sending a password reset link or code to the user's registered contact information. The actual
        /// password reset must be completed in a subsequent step.</remarks>
        /// <param name="request">The request data containing user identification details required to initiate the forgot password process.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult indicating the result of the forgot password request. Returns a success response if the
        /// process is initiated, or an error response if the request fails due to validation, conflict, permission, or
        /// not found errors.</returns>
        [HttpPost("forgot-password-request")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                await _authService.InitiateForgotPassword(request,cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(null, "Forgot password process initiated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


        //=====================================================================================================================================================================||
        /// <summary>
        /// Verifies a forgot password request using the provided verification data.
        /// </summary>
        /// <param name="request">An object containing the verification details for the forgot password request. Cannot be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the verification operation. Returns a success response if the
        /// request is verified; otherwise, returns an error response with the appropriate status code.</returns>
        [HttpPost("verify-forgot-password-request")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> VerifyForgotPasswordRequest([FromBody] VerifyForgotPasswordRequestDto request, CancellationToken cancellationToken)
        {
            try
            {   
                var response= await _authService.VerifyForgotPasswordRequestAsync(request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(response, "Forgot password request verified successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //=====================================================================================================================================================================||
        /// <summary>
        /// Resets the user's password using the provided reset request data.   
        /// </summary>
        /// <remarks>This endpoint is typically used when a user needs to reset their password, such as
        /// after a forgotten password workflow. The request must include all necessary information for password reset
        /// as defined by the ResetPasswordRequestDto.</remarks>
        /// <param name="request">An object containing the information required to reset the password, such as the user's identifier and new
        /// password details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests while the operation is in progress.</param>
        /// <returns>An IActionResult indicating the result of the password reset operation. Returns a success response if the
        /// password is changed successfully, or an error response if the operation fails.</returns>
        [HttpPatch("reset-password")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ApiResponse<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request, CancellationToken cancellationToken)
        {
            try
            {               
                await _authService.ResetPasswordAsync(request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(null,"Password Changed Successfully"));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //=====================================================================================================================================================================||











































        private string? GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }

        private string? GetUserAgent()
        {
            return Request.Headers.UserAgent.ToString();
        }
    }
}
