using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Exams.Models.Dtos;
using SchoolManagement.Modules.v1.Exams.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Exams.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/marks")]
    [ApiController]
    [Authorize]
    public class MarkController : ControllerBase
    {
        private readonly MarkService _markService;

        public MarkController(MarkService markService)
        {
            _markService = markService;
        }

        //============================================================================================================================================\\
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        public async Task<IActionResult> GetByExamPaper([FromQuery] string examPaperId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _markService.GetByExamPaperAsync(examPaperId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Marks fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPost]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        public async Task<IActionResult> UpsertMark([FromBody] StudentMarkUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _markService.UpsertMarkAsync(request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Mark saved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPost("bulk")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.SchoolManagers)]
        public async Task<IActionResult> BulkUpsert([FromBody] List<StudentMarkUpsertDto> requests, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _markService.BulkUpsertMarksAsync(requests, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Marks saved successfully."));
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
