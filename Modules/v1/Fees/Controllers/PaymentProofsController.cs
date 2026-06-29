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
    [Route("api/v{version:apiVersion}/payment-proofs")]
    [ApiController]
    [Authorize]
    public class PaymentProofController : ControllerBase
    {
        private readonly PaymentProofService _paymentProofService;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymentProofController(PaymentProofService paymentProofService, UserManager<ApplicationUser> userManager)
        {
            _paymentProofService = paymentProofService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Submits a payment proof (screenshot) for fee payment. Accessible to Students and Guardians.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<PaymentProofDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Submit([FromBody] SubmitPaymentProofDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.PayerUserId = user?.Id ?? string.Empty;
                var result = await _paymentProofService.SubmitAsync(request, cancellationToken);
                return Ok(ApiResponse<PaymentProofDto>.SuccessResponse(result, "Payment proof submitted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all payment proofs for a student. Accessible to SchoolReaders, Students, and Guardians.
        /// </summary>
        [HttpGet("student/{studentId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<PaymentProofDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByStudent(string studentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _paymentProofService.GetByStudentAsync(studentId, cancellationToken);
                return Ok(ApiResponse<List<PaymentProofDto>>.SuccessResponse(result, "Payment proofs fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all pending payment proofs for a school. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpGet("pending")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<List<PaymentProofDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPendingForSchool([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _paymentProofService.GetPendingForSchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<List<PaymentProofDto>>.SuccessResponse(result, "Pending payment proofs fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Approves a pending payment proof with a verified amount. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school approval is blocked via JWT school context validation.
        /// </summary>
        [HttpPost("{proofId}/approve")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<PaymentProofDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Approve(string proofId, [FromQuery] string schoolId, [FromBody] ReviewPaymentProofDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolIdClaim = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _paymentProofService.ApproveAsync(proofId, schoolIdClaim, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<PaymentProofDto>.SuccessResponse(result, "Payment proof approved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Rejects a pending payment proof with a reason. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school rejection is blocked via JWT school context validation.
        /// </summary>
        [HttpPost("{proofId}/reject")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<PaymentProofDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Reject(string proofId, [FromQuery] string schoolId, [FromBody] ReviewPaymentProofDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolIdClaim = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _paymentProofService.RejectAsync(proofId, schoolIdClaim, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<PaymentProofDto>.SuccessResponse(result, "Payment proof rejected successfully."));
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
