using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Library.Models.Dtos;
using SchoolManagement.Modules.v1.Library.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Library.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/book-issues")]
    [ApiController]
    [Authorize]
    public class BookIssueController : ControllerBase
    {
        private readonly BookIssueService _bookIssueService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookIssueController(BookIssueService bookIssueService, UserManager<ApplicationUser> userManager)
        {
            _bookIssueService = bookIssueService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\

        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Librarian)]
        public async Task<IActionResult> IssueBook([FromBody] IssueBookDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.IssuedByUserId = user?.Id ?? string.Empty;
                var result = await _bookIssueService.IssueBookAsync(request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Book issued successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpPost("{bookIssueId}/return")]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Librarian)]
        public async Task<IActionResult> ReturnBook(string bookIssueId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var request = new ReturnBookDto { ReturnedByUserId = user?.Id ?? string.Empty };
                var result = await _bookIssueService.ReturnBookAsync(bookIssueId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Book returned successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpPost("{bookIssueId}/renew")]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Librarian)]
        public async Task<IActionResult> RenewBook(string bookIssueId, [FromBody] RenewBookDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.RenewedByUserId = user?.Id ?? string.Empty;
                var result = await _bookIssueService.RenewBookAsync(bookIssueId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Book renewed successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }
        //============================================================================================================================================\\

        [HttpGet("{bookIssueId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Librarian + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        public async Task<IActionResult> GetById(string bookIssueId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bookIssueService.GetByIdAsync(bookIssueId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Book issue fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpGet("active")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Librarian)]
        public async Task<IActionResult> GetActiveBySchool([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bookIssueService.GetActiveIssuesBySchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Active book issues fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpGet("my")]
        [Authorize(Roles = RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        public async Task<IActionResult> GetMyIssues(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _bookIssueService.GetIssuesByBorrowerAsync(user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Book issues fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpGet("overdue")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Librarian)]
        public async Task<IActionResult> GetOverdue([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bookIssueService.GetOverdueIssuesAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Overdue book issues fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpPost("{bookIssueId}/send-reminder")]
        [Authorize(Roles = RoleNames.SchoolManagers + "," + RoleNames.Librarian)]
        public async Task<IActionResult> SendReminder(string bookIssueId, [FromBody] SendLibraryReminderDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                request.SentByUserId = user?.Id ?? string.Empty;
                await _bookIssueService.SendReminderLogAsync(bookIssueId, request, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(true, "Reminder sent successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\

        [HttpGet("{bookIssueId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Librarian)]
        public async Task<IActionResult> ValidateOwnership(string bookIssueId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _bookIssueService.ValidateBookIssueOwnershipAsync(schoolId, bookIssueId, cancellationToken);
                return Ok(ApiResponse<object>.SuccessResponse(result, "Book issue ownership validated successfully."));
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
