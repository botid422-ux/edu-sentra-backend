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
    [Route("api/v{version:apiVersion}/student-fees")]
    [ApiController]
    [Authorize]
    public class StudentFeeController : ControllerBase
    {
        private readonly StudentFeeService _studentFeeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudentFeeController(StudentFeeService studentFeeService, UserManager<ApplicationUser> userManager)
        {
            _studentFeeService = studentFeeService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all fee dues for a student within an academic year. Accessible to SchoolReaders, Teachers, Students, and Guardians.
        /// </summary>
        [HttpGet("dues")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<StudentFeeDueDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudentDues([FromQuery] string schoolId, [FromQuery] string studentId, [FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _studentFeeService.GetStudentDuesAsync(schoolId, studentId, academicYearId, cancellationToken);
                return Ok(ApiResponse<List<StudentFeeDueDto>>.SuccessResponse(result, "Student dues fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets a fee summary (totals and counts) for a student within an academic year. Accessible to SchoolReaders, Teachers, Students, and Guardians.
        /// </summary>
        [HttpGet("summary")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<StudentFeeSummaryDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudentSummary([FromQuery] string schoolId, [FromQuery] string studentId, [FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _studentFeeService.GetStudentFeeSummaryAsync(schoolId, studentId, academicYearId, cancellationToken);
                return Ok(ApiResponse<StudentFeeSummaryDto>.SuccessResponse(result, "Student fee summary fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Generates fee dues for all students in a class based on the class fee structure. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("generate-dues")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GenerateDuesFromClassStructure([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _studentFeeService.GenerateDuesFromClassStructureAsync(schoolId, academicYearId, classId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<int>.SuccessResponse(result, "Student dues generated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Allocates a verified payment proof amount to outstanding student fee dues.
        /// Accessible to SuperAdmin and SchoolAdmin. Cross-school access is blocked via JWT school context.
        /// </summary>
        [HttpPost("allocate-payment")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> AllocateApprovedPaymentProof([FromQuery] string schoolId, [FromQuery] string feePaymentProofId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var schoolIdClaim = User.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
                var result = await _studentFeeService.AllocateApprovedPaymentProofAsync(feePaymentProofId, schoolIdClaim, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<int>.SuccessResponse(result, "Payment allocated successfully."));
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
