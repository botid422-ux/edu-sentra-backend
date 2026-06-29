using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.StudyMaterials.Models.Dtos;
using SchoolManagement.Modules.v1.StudyMaterials.Services;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.StudyMaterials.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/study-materials")]
    [ApiController]
    [Authorize]
    public class StudyMaterialController : ControllerBase
    {
        private readonly StudyMaterialService _studyMaterialService;
        private readonly UserManager<ApplicationUser> _userManager;

        public StudyMaterialController(StudyMaterialService studyMaterialService, UserManager<ApplicationUser> userManager)
        {
            _studyMaterialService = studyMaterialService;
            _userManager = userManager;
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets all study materials for a school. Accessible to SchoolReaders, Teachers, Students, and Guardians.
        /// </summary>
        /// <remarks>
        /// Optionally filter by only published materials using the <c>onlyPublished</c> query parameter.
        /// </remarks>
        [HttpGet]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<List<StudyMaterialDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBySchool([FromQuery] string schoolId, [FromQuery] bool onlyPublished = false, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _studyMaterialService.GetBySchoolAsync(schoolId, onlyPublished, cancellationToken);
                return Ok(ApiResponse<List<StudyMaterialDto>>.SuccessResponse(result, "Study materials fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Gets a single study material by ID with its attachments. Accessible to SchoolReaders, Teachers, Students, and Guardians.
        /// </summary>
        [HttpGet("{studyMaterialId}")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher + "," + RoleNames.Student + "," + RoleNames.Guardian)]
        [ProducesResponseType(typeof(ApiResponse<StudyMaterialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string studyMaterialId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _studyMaterialService.GetByIdAsync(studyMaterialId, cancellationToken);
                return Ok(ApiResponse<StudyMaterialDto>.SuccessResponse(result, "Study material fetched successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Creates a new study material with optional file attachments. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<StudyMaterialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] StudyMaterialUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _studyMaterialService.CreateAsync(request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<StudyMaterialDto>.SuccessResponse(result, "Study material created successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Updates a study material's title, description, and file attachments. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPut("{studyMaterialId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<StudyMaterialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string studyMaterialId, [FromBody] StudyMaterialUpsertDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _studyMaterialService.UpdateAsync(studyMaterialId, request, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<StudyMaterialDto>.SuccessResponse(result, "Study material updated successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Publishes a study material, making it visible to students and guardians. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("{studyMaterialId}/publish")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<StudyMaterialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Publish(string studyMaterialId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _studyMaterialService.PublishAsync(studyMaterialId, new StudyMaterialPublishDto
                {
                    PublishedByUserId = user?.Id ?? string.Empty
                }, cancellationToken);
                return Ok(ApiResponse<StudyMaterialDto>.SuccessResponse(result, "Study material published successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Unpublishes a study material, hiding it from students and guardians. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpPost("{studyMaterialId}/unpublish")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<StudyMaterialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UnPublish(string studyMaterialId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _studyMaterialService.UnPublishAsync(studyMaterialId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<StudyMaterialDto>.SuccessResponse(result, "Study material unpublished successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Soft-deletes a study material. Accessible to SuperAdmin and SchoolAdmin.
        /// </summary>
        [HttpDelete("{studyMaterialId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string studyMaterialId, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                await _studyMaterialService.DeleteAsync(studyMaterialId, user?.Id ?? string.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(true, "Study material deleted successfully."));
            }
            catch (ConflictException ex) { return Conflict(new ApiErrorResponse(409, "Conflict occurred while processing the request.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ForbiddenException ex) { return StatusCode(403, new ApiErrorResponse(403, "You do not have permission to perform this action.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (NotFoundException ex) { return NotFound(new ApiErrorResponse(404, "Resource not found.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
            catch (ValidationException ex) { return BadRequest(new ApiErrorResponse(400, ex.Message, null, HttpContext.TraceIdentifier)); }
            catch (Exception ex) { return StatusCode(500, new ApiErrorResponse(500, "An unexpected error occurred.", new[] { ex.Message, ex.InnerException?.Message }, HttpContext.TraceIdentifier)); }
        }

        //============================================================================================================================================\\
        /// <summary>
        /// Validates that a study material belongs to the specified school. Accessible to SchoolReaders.
        /// </summary>
        [HttpGet("{studyMaterialId}/validate-ownership")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string studyMaterialId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _studyMaterialService.ValidateStudyMaterialOwnershipAsync(schoolId, studyMaterialId, cancellationToken);
                return Ok(ApiResponse<bool>.SuccessResponse(result, "Study material ownership validated successfully."));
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
