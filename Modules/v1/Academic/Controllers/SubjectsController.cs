using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Modules.v1.Academic.Controllers
{
    [Route("api/v{version:apiVersion}/subjects")]
    [Authorize(Roles = RoleNames.SchoolReaders)]
    public class SubjectController : BaseController
    {
        private readonly SubjectService _subjectService;

        public SubjectController(SubjectService subjectService, UserManager<ApplicationUser> userManager)
            : base(userManager)
        {
            _subjectService = subjectService;
        }

        /// <summary>
        /// Retrieves the list of academic subjects associated with the specified academic class.
        /// </summary>
        [HttpGet("academic-list")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAcademicSubjects([FromQuery] string academicClassId, CancellationToken cancellationToken = default)
        {
            var result = await _subjectService.GetAcademicSubjectsAsync(academicClassId, cancellationToken);
            return Ok(result, "Academic subjects fetched successfully.");
        }

        /// <summary>
        /// Retrieves the list of subjects associated with the specified class.
        /// </summary>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByClass([FromQuery] string classId, CancellationToken cancellationToken = default)
        {
            var result = await _subjectService.GetByClassAsync(classId, cancellationToken);
            return Ok(result, "Subjects fetched successfully.");
        }

        /// <summary>
        /// Retrieves the subject identified by the specified subject ID.
        /// </summary>
        [HttpGet("{subjectId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string subjectId, CancellationToken cancellationToken = default)
        {
            var result = await _subjectService.GetByIdAsync(subjectId, cancellationToken);
            return Ok(result, "Subject fetched successfully.");
        }

        /// <summary>
        /// Creates a new subject for the specified class.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromQuery] string classId, [FromBody] SubjectUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _subjectService.CreateAsync(classId, request, cancellationToken);
            return CreatedResponse(result, "Subject created successfully.");
        }

        /// <summary>
        /// Assigns default subjects to the specified class based on its academic level.
        /// </summary>
        [HttpPost("assign-defaults")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<AssignDefaultSubjectsResultDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> AssignDefaultSubjects([FromQuery] string classId, CancellationToken cancellationToken = default)
        {
            var currentUser = await RequireCurrentUserAsync();
            var result = await _subjectService.AssignDefaultSubjectsAsync(classId, currentUser.Id, cancellationToken);
            return Ok(result, result.Message);
        }

        /// <summary>
        /// Updates the details of an existing subject.
        /// </summary>
        [HttpPut("{subjectId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string subjectId, [FromBody] SubjectUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _subjectService.UpdateAsync(subjectId, request, cancellationToken);
            return Ok(result, "Subject updated successfully.");
        }

        /// <summary>
        /// Deletes the subject identified by the specified subject ID.
        /// </summary>
        [HttpDelete("{subjectId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string subjectId, CancellationToken cancellationToken = default)
        {
            await _subjectService.DeleteAsync(subjectId, cancellationToken);
            return SuccessResponse("Subject deleted successfully.");
        }

        /// <summary>
        /// Assigns a teacher to a subject within the current school context.
        /// </summary>
        [HttpPost("{subjectId}/assign-teacher")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> AssignTeacher(string subjectId, [FromQuery] string teacherId, CancellationToken cancellationToken = default)
        {
            var currentUser = await RequireCurrentUserAsync();
            await _subjectService.AssignTeacherAsync(subjectId, teacherId, currentUser.Id, cancellationToken);
            return SuccessResponse("Teacher assigned successfully.");
        }

        /// <summary>
        /// Removes the assignment of a teacher from a specified subject.
        /// </summary>
        [HttpPost("{subjectId}/remove-teacher-assignment")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveTeacherAssignment(string subjectId, [FromQuery] string teacherId, CancellationToken cancellationToken = default)
        {
            var currentUser = await RequireCurrentUserAsync();
            await _subjectService.RemoveTeacherAssignmentAsync(subjectId, teacherId, currentUser.Id, cancellationToken);
            return SuccessResponse("Teacher assignment removed successfully.");
        }

        /// <summary>
        /// Retrieves subject lookup data for dropdowns and selection controls.
        /// </summary>
        /// <param name="schoolId">The school to get subjects for.</param>
        /// <param name="academicYearId">The academic year to filter by.</param>
        /// <param name="classId">The class to filter subjects by.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of subject lookup items.</returns>
        [HttpGet("lookup")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLookup([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, CancellationToken cancellationToken = default)
        {
            var result = await _subjectService.GetSubjectLookupAsync(schoolId, academicYearId, classId, cancellationToken);
            return Ok(result, "Subject lookup fetched successfully.");
        }

        /// <summary>
        /// Validates whether the specified subject belongs to the given school.
        /// </summary>
        /// <param name="subjectId">The ID of the subject to validate.</param>
        /// <param name="schoolId">The school to check ownership against.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>True if the subject belongs to the school.</returns>
        [HttpGet("{subjectId}/validate-ownership")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string subjectId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _subjectService.ValidateSubjectOwnershipAsync(schoolId, subjectId, cancellationToken);
            return Ok(result, "Subject ownership validated successfully.");
        }
    }
}
