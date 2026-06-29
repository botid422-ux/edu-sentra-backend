using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Files.Models.Dtos.SchoolManagement.Modules.v1.Files.Models.Dtos;
using SchoolManagement.Modules.v1.Files.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Files.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/file")]
    [ApiController]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly FileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;

        public FilesController(FileService fileService, UserManager<ApplicationUser> userManager)
        {
            _fileService = fileService;
            _userManager = userManager;
        }

        //===================================================================||
        /// <summary>
        /// Handles file upload requests for a specific school tenant.
        /// </summary>
        /// <remarks>The maximum allowed upload size is 50 MB. The uploaded file is associated with the
        /// specified school and the authenticated user.</remarks>
        /// <param name="file">The file to upload. Maximum size is 50 MB.</param>
        /// <param name="schoolId">The school to associate the file with.</param>
        /// <param name="isPublic">Whether the file should be publicly accessible.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>File details including the stored file ID, name, and size.</returns>
        [HttpPost("upload")]
        [RequestSizeLimit(50_000_000)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<FileUploadResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Upload(IFormFile file, [FromForm] string schoolId, [FromForm] bool isPublic = false, CancellationToken cancellationToken = default)
        {
            try
            {
                var uploadedByUser = await _userManager.GetUserAsync(User);
                var result = await _fileService.UploadAsync(file, schoolId, uploadedByUser.Id, isPublic, cancellationToken);
                return Ok(ApiResponse<FileUploadResponseDto>.SuccessResponse(result, "File uploaded successfully."));
            }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //===================================================================||
        /// <summary>
        /// Retrieves the file with the specified identifier.
        /// </summary>
        /// <param name="fileId">The unique identifier of the file.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The file content with appropriate content type.</returns>
        [HttpGet("{fileId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(string fileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                return (await _fileService.GetByIdAsync(user, fileId, cancellationToken));
            }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "File not found.", new[] { ex.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to access this file.", new[] { ex.Message }, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return NotFound(new ApiErrorResponse(404, "File not found.", new[] { ex.Message }, HttpContext.TraceIdentifier)); }
        }

        //===================================================================||
        /// <summary>
        /// Downloads the file associated with the specified file identifier.
        /// </summary>
        /// <param name="fileId">The unique identifier of the file to download.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The file as a downloadable attachment.</returns>
        [HttpGet("{fileId}/download")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Download(string fileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _fileService.OpenReadAsync(user, fileId, cancellationToken);
                if (result == null)
                    return NotFound(new ApiErrorResponse(404, "File not found.", null, HttpContext.TraceIdentifier));
                return result;
            }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to access this file.", new[] { ex.Message }, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return NotFound(new ApiErrorResponse(404, "File not found.", new[] { ex.Message }, HttpContext.TraceIdentifier)); }
        }

        //===================================================================||
        /// <summary>
        /// Deletes (soft-delete) the specified file by its identifier.
        /// </summary>
        /// <param name="fileId">The unique identifier of the file to delete.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A success response if the file was deleted.</returns>
        [HttpDelete("{fileId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(string fileId, CancellationToken cancellationToken = default)
        {
            try
            {
                var deleted = await _fileService.SoftDeleteAsync(fileId, cancellationToken);
                if (!deleted)
                    return NotFound(new ApiErrorResponse(404, "File not found.", null, HttpContext.TraceIdentifier));
                return Ok(ApiResponse<object>.SuccessResponse(true, "File deleted successfully."));
            }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message }, HttpContext.TraceIdentifier)); }
        }

        //===================================================================||
        /// <summary>
        /// Retrieves the list of files associated with the specified school.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of file metadata for the school.</returns>
        [HttpGet("school/{schoolId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<FileListItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBySchool(string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var files = await _fileService.GetBySchoolAsync(schoolId, cancellationToken);
                return Ok(ApiResponse<List<FileListItemDto>>.SuccessResponse(files, "Files fetched successfully."));
            }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message }, HttpContext.TraceIdentifier)); }
        }
    }
}
