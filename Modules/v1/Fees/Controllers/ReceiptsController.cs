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
    [Route("api/v{version:apiVersion}/receipts")]
    [ApiController]
    [Authorize]
    public class ReceiptController : ControllerBase
    {
        private readonly ReceiptService _receiptService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReceiptController(ReceiptService receiptService, UserManager<ApplicationUser> userManager)
        {
            _receiptService = receiptService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Generates a new receipt for a verified payment proof. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<ReceiptDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Generate([FromBody] GenerateReceiptDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.GeneratedByUserId = user?.Id ?? string.Empty;
                var result = await _receiptService.GenerateAsync(request, cancellationToken);
                return Ok(ApiResponse<ReceiptDto>.SuccessResponse(result, "Receipt generated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets a receipt by ID. Accessible to SchoolReaders, Students, and Guardians.
        /// Cross-school access is blocked via JWT school context validation.
        /// </summary>
        [HttpGet("{receiptId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<ReceiptDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string receiptId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var schoolIdClaim = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _receiptService.GetByIdAsync(receiptId, schoolIdClaim, cancellationToken);
                return Ok(ApiResponse<ReceiptDto>.SuccessResponse(result, "Receipt fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all receipts for a student within a school. Accessible to SchoolReaders, Students, and Guardians.
        /// </summary>
        [HttpGet("student/{studentId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<ReceiptDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByStudent(string studentId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _receiptService.GetByStudentAsync(schoolId, studentId, cancellationToken);
                return Ok(ApiResponse<List<ReceiptDto>>.SuccessResponse(result, "Receipts fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Reverses an active receipt with a reason. Accessible to SuperAdmin and SchoolAdmin.
        /// Cross-school reversal is blocked via JWT school context validation.
        /// </summary>
        [HttpPost("{receiptId}/reverse")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<ReceiptDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Reverse(string receiptId, [FromBody] ReverseReceiptDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.ReversedByUserId = user?.Id ?? string.Empty;
                var schoolIdClaim = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _receiptService.ReverseAsync(receiptId, schoolIdClaim, request, cancellationToken);
                return Ok(ApiResponse<ReceiptDto>.SuccessResponse(result, "Receipt reversed successfully."));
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
