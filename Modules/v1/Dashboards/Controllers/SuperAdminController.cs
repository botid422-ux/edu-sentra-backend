using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Dashboards.Models.Dtos;
using SchoolManagement.Modules.v1.Dashboards.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Dashboards.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/super-admin")]
    [ApiController]
    [Authorize(Roles = "superadmin")]
    public class SuperAdminController : ControllerBase
    {
        private readonly SuperAdminService _dashboardService;
        private readonly UserManager<ApplicationUser> _userManager;

        public SuperAdminController(SuperAdminService dashboardService, UserManager<ApplicationUser> userManager )
        {
            _dashboardService = dashboardService;
            _userManager = userManager; 
        }



        /// <summary>
        /// Retrieves the dashboard data for the SuperAdmin, including key metrics and summary information relevant to
        /// system administration.
        /// </summary>
        /// <remarks>This endpoint is intended for SuperAdmin users and returns aggregated data for
        /// system-wide monitoring. The response includes status codes for common error scenarios such as validation
        /// failures, permission issues, or resource conflicts.</remarks>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>An IActionResult containing an ApiResponse with the SuperAdmin dashboard data if successful; otherwise, an
        /// error response describing the failure.</returns>
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SuperAdminDashboardDto>), StatusCodes.Status200OK)]
        [HttpGet("dashboard")]            
        public async Task<IActionResult> GetSuperAdminDashboard(CancellationToken cancellationToken)
        {
            try
            {
                var result = await _dashboardService.GetSuperAdminDashboardAsync(cancellationToken);
                return Ok(ApiResponse<SuperAdminDashboardDto>.SuccessResponse(result, "Dashboard retrieved successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }


        }


        //============================================================================================================================================\\


        /// <summary>
        /// Approves a pending school registration request as a SuperAdmin.
        /// </summary>
        /// <remarks>This endpoint is restricted to authorized users with SuperAdmin privileges. The
        /// school registration must be in a pending state to be approved. Appropriate error responses are returned for
        /// conflict, forbidden access, not found, or validation failures.</remarks>
        /// <param name="req">The request data containing information required to approve the school.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An IActionResult containing the result of the approval operation. Returns a 200 OK response with the updated
        /// SuperAdmin dashboard data if successful, or an error response if the operation fails.</returns>
        [HttpPost("approve/school")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SuperAdminDashboardDto>), StatusCodes.Status200OK)]       
        public async Task<IActionResult> ApproveSchool(ApproveSchoolRequestDto req, CancellationToken cancellationToken)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User); 
                var result = await _dashboardService.ApproveSchoolAsync(user?.Id, req, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "School Approved Successfully!!"));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }


















    }
}
