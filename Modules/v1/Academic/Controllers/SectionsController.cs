using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Modules.v1.Academic.Controllers
{
    [Route("api/v{version:apiVersion}/sections")]
    [Authorize(Roles = RoleNames.SchoolReaders)]
    public class SectionController : BaseController
    {
        private readonly SectionService _sectionService;
        private readonly ApplicationDbContext _context;

        public SectionController(SectionService sectionService, UserManager<ApplicationUser> userManager, ApplicationDbContext context)
            : base(userManager)
        {
            _sectionService = sectionService;
            _context = context;
        }

        /// <summary>
        /// Retrieves all sections associated with the specified class identifier.
        /// </summary>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<SectionDtos>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByClass([FromQuery] string classId, CancellationToken cancellationToken = default)
        {
            var result = await _sectionService.GetByClassAsync(classId, cancellationToken);
            return Ok(result, "Sections fetched successfully.");
        }

        /// <summary>
        /// Retrieves the details of a section by its unique identifier.
        /// </summary>
        [HttpGet("{sectionId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<SectionAllDetailDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string sectionId, CancellationToken cancellationToken = default)
        {
            var result = await _sectionService.GetByIdAsync(sectionId, cancellationToken);
            return Ok(result, "Section fetched successfully.");
        }

        /// <summary>
        /// Creates a new section within the specified academic class.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromQuery] string classId, [FromBody] SectionUpsertDto request, CancellationToken cancellationToken = default)
        {
            // SchoolAdmin ownership check
            var currentUser = await CurrentUserAsync();
            if (currentUser != null)
            {
                var isSchoolAdmin = await CurrentUserRolesAsync();
                if (isSchoolAdmin.Contains(RoleNames.SchoolAdmin))
                {
                    var academicClass = await _context.AcademicClasses
                        .Include(ac => ac.School)
                        .FirstOrDefaultAsync(ac => ac.Id == classId, cancellationToken);
                    var schoolAdmin = await _context.SchoolAdmins
                        .Include(sa => sa.School)
                        .FirstOrDefaultAsync(sa => sa.Id == currentUser.Id, cancellationToken);

                    if (academicClass != null && schoolAdmin != null && academicClass.SchoolId != schoolAdmin.SchoolId)
                    {
                        throw new ForbiddenException("You do not have permission to create a section for this school.");
                    }
                }
            }

            var result = await _sectionService.CreateAsync(classId, request, cancellationToken);
            return CreatedResponse(result, "Section created successfully.");
        }

        /// <summary>
        /// Updates the details of an existing section.
        /// </summary>
        /// <param name="sectionId">The ID of the section to update.</param>
        /// <param name="request">The updated section data.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>The updated section details.</returns>
        [HttpPut("{sectionId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string sectionId, [FromBody] SectionUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _sectionService.UpdateAsync(sectionId, request, cancellationToken);
            return Ok(result, "Section updated successfully.");
        }

        /// <summary>
        /// Deletes the specified section.
        /// </summary>
        /// <param name="sectionId">The ID of the section to delete.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A success response if the section was deleted.</returns>
        [HttpDelete("{sectionId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string sectionId, CancellationToken cancellationToken = default)
        {
            await _sectionService.DeleteAsync(sectionId, cancellationToken);
            return SuccessResponse("Section deleted successfully.");
        }

        /// <summary>
        /// Assigns a class teacher to the specified section.
        /// </summary>
        /// <param name="sectionId">The ID of the section.</param>
        /// <param name="teacherId">The ID of the teacher to assign.</param>
        /// <param name="assignedByUserId">The user performing the assignment.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A success response if the teacher was assigned.</returns>
        [HttpPost("{sectionId}/assign-class-teacher")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> AssignClassTeacher(string sectionId, [FromQuery] string teacherId, [FromQuery] string assignedByUserId, CancellationToken cancellationToken = default)
        {
            await _sectionService.AssignClassTeacherAsync(sectionId, teacherId, assignedByUserId, cancellationToken);
            return SuccessResponse("Class teacher assigned successfully.");
        }

        /// <summary>
        /// Removes the class teacher from the specified section.
        /// </summary>
        /// <param name="sectionId">The ID of the section.</param>
        /// <param name="removedByUserId">The user performing the removal.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A success response if the teacher was removed.</returns>
        [HttpPost("{sectionId}/remove-class-teacher")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> RemoveClassTeacher(string sectionId, [FromQuery] string removedByUserId, CancellationToken cancellationToken = default)
        {
            await _sectionService.RemoveClassTeacherAsync(sectionId, removedByUserId, cancellationToken);
            return SuccessResponse("Class teacher removed successfully.");
        }

        /// <summary>
        /// Retrieves section lookup data for dropdowns and selection controls.
        /// </summary>
        /// <param name="schoolId">The school to get sections for.</param>
        /// <param name="academicYearId">The academic year to filter by.</param>
        /// <param name="classId">The class to filter sections by.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A list of section lookup items.</returns>
        [HttpGet("lookup")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLookup([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromQuery] string classId, CancellationToken cancellationToken = default)
        {
            var result = await _sectionService.GetSectionLookupAsync(schoolId, academicYearId, classId, cancellationToken);
            return Ok(result, "Section lookup fetched successfully.");
        }

        /// <summary>
        /// Validates whether the specified section belongs to the given school.
        /// </summary>
        /// <param name="sectionId">The ID of the section to validate.</param>
        /// <param name="schoolId">The school to check ownership against.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>True if the section belongs to the school.</returns>
        [HttpGet("{sectionId}/validate-ownership")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string sectionId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _sectionService.ValidateSectionOwnershipAsync(schoolId, sectionId, cancellationToken);
            return Ok(result, "Section ownership validated successfully.");
        }
    }
}
