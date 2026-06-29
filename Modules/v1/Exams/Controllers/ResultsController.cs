using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Exams.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Exams.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/results")]
    [ApiController]
    [Authorize]
    public class ResultController : ControllerBase
    {
        private readonly ResultService _resultService;

        public ResultController(ResultService resultService)
        {
            _resultService = resultService;
        }

        //============================================================================================================================================\\
        [HttpGet("student")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        public async Task<IActionResult> GetStudentResult([FromQuery] string examSectionId, [FromQuery] string enrollmentId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _resultService.GetStudentResultAsync(examSectionId, enrollmentId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Student result fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpGet("section")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        public async Task<IActionResult> GetSectionResults([FromQuery] string examSectionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _resultService.GetSectionResultsAsync(examSectionId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Section results fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPost("section/calculate")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        public async Task<IActionResult> CalculateAndSaveSectionResults([FromQuery] string examSectionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _resultService.CalculateAndSaveSectionResultsAsync(examSectionId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Section results calculated successfully."));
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
