using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Dashboards.Services;
using System.ComponentModel.DataAnnotations;
using SchoolManagement.Modules.v1.Dashboards.Models.Dtos;

namespace SchoolManagement.Modules.v1.Dashboards.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/school")]
    [ApiController]
   
    public class SchoolAdminController : ControllerBase
    {
        private readonly SchoolAdminService _schoolAdminService;
        private readonly UserManager<ApplicationUser> _userManager;

        public SchoolAdminController(SchoolAdminService schoolAdminService, UserManager<ApplicationUser> userManager)
        {
            _schoolAdminService = schoolAdminService;
            _userManager = userManager;
        }


        /// <summary>
        /// Retrieves dashboard details for a school administrator, including relevant metrics and summary information
        /// for the specified school.
        /// </summary>
        /// <remarks>This endpoint is accessible only to users with the 'schooladmin' or 'superadmin'
        /// roles. The response includes summary information tailored to the requesting user's permissions and the
        /// specified school.</remarks>
        /// <param name="schoolId">The unique identifier of the school for which to fetch dashboard data. If null, the dashboard for the
        /// current user's associated school is returned.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>An IActionResult containing the dashboard details if successful; otherwise, an error response describing the
        /// failure.</returns>
        [Authorize(Roles = "schooladmin,superadmin")]       
        [HttpGet("dashboard")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SchoolAdminDashboardDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSchoolAdminDashboard([FromQuery] string? schoolId, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _schoolAdminService.GetSchoolAdminDashboardAsync(user, schoolId,  cancellationToken);
                return Ok(ApiResponse<SchoolAdminDashboardDto>.SuccessResponse(result, "Dashboard details fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


















    }
}
