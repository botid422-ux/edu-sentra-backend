using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Teachers.Models.Dtos;
using SchoolManagement.Modules.v1.Teachers.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Teachers.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/teacher-roles")]
    [ApiController]
    [Authorize]
    public class TeacherRoleController : ControllerBase
    {
        private readonly TeacherRoleService _teacherRoleService;

        public TeacherRoleController(TeacherRoleService teacherRoleService)
        {
            _teacherRoleService = teacherRoleService;
        }

        //============================================================================================================================================\\
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        public async Task<IActionResult> GetTeacherRoles([FromQuery] string applicationUserId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _teacherRoleService.GetTeacherRolesAsync(applicationUserId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher roles fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        [HttpPut]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        public async Task<IActionResult> UpdateTeacherRoles([FromQuery] string schoolId, [FromBody] TeacherRoleUpdateDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var actorUserId = User.FindFirst("uid")?.Value ?? User.FindFirst("sub")?.Value ?? string.Empty;
                var result = await _teacherRoleService.UpdateTeacherRolesAsync(schoolId, request, actorUserId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Teacher roles updated successfully."));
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
