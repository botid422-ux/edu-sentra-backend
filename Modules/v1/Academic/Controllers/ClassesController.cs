using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Models.Enums;
using SchoolManagement.Modules.v1.Academic.Services;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagement.Modules.v1.Academic.Controllers
{
    [Route("api/v{version:apiVersion}/classes")]
    [Authorize(Roles = RoleNames.SchoolReaders)]
    public class ClassController : BaseController
    {
        private readonly ClassService _classService;
        private readonly ApplicationDbContext _context;

        public ClassController(ClassService classService, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
            : base(userManager)
        {
            _classService = classService;
            _context = context;
        }

        /// <summary>
        /// Retrieves the list of academic levels (e.g., Primary, Secondary) for a specified school.
        /// </summary>
        /// <param name="academicId">The unique identifier of the school.</param>
        /// <returns>A list of available academic levels or a message if not available.</returns>
        [HttpGet("academic-levels")]
        [AllowAnonymous]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromQuery] string academicId)
        {
            bool IsSchool = await _context.Schools.AnyAsync(s => s.Id == academicId);
            object levels;
            if (IsSchool)
            {
                levels = AcademicLevel.Levels.Select(l => new { Name = l.Key }).ToList();
            }
            else
            {
                levels = new { message = "Available Soon" };
            }
            return Ok(levels, "Academic levels fetched successfully.");
        }

        /// <summary>
        /// Retrieves a list of classes for the specified academic year.
        /// </summary>
        [HttpGet]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByAcademicYear([FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _classService.GetByAcademicYearAsync(academicYearId, cancellationToken);
            return Ok(result, "Classes fetched successfully.");
        }

        /// <summary>
        /// Retrieves the details of a class by its unique identifier.
        /// </summary>
        [HttpGet("{classId}")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(string classId, CancellationToken cancellationToken = default)
        {
            var result = await _classService.GetByIdAsync(classId, cancellationToken);
            return Ok(result, "Class fetched successfully.");
        }

        /// <summary>
        /// Creates a new academic class for the specified school and academic year.
        /// </summary>
        [HttpPost]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromQuery] string schoolId, [FromQuery] string academicYearId, [FromBody] AcademicClassUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _classService.CreateAsync(schoolId, academicYearId, request, cancellationToken);
            return CreatedResponse(result, "Class created successfully.");
        }

        /// <summary>
        /// Updates the details of an existing academic class.
        /// </summary>
        [HttpPut("{classId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(string classId, [FromBody] AcademicClassUpsertDto request, CancellationToken cancellationToken = default)
        {
            var result = await _classService.UpdateAsync(classId, request, cancellationToken);
            return Ok(result, "Class updated successfully.");
        }

        /// <summary>
        /// Deletes the specified class from the system.
        /// </summary>
        [HttpDelete("{classId}")]
        [Authorize(Roles = RoleNames.SchoolManagers)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(string classId, CancellationToken cancellationToken = default)
        {
            await _classService.DeleteAsync(classId, cancellationToken);
            return SuccessResponse("Class deleted successfully.");
        }

        /// <summary>
        /// Retrieves a lookup of classes for the specified school and academic year.
        /// </summary>
        [HttpGet("lookup")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<List<object>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLookup([FromQuery] string schoolId, [FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _classService.GetClassLookupAsync(schoolId, academicYearId, cancellationToken);
            return Ok(result, "Class lookup fetched successfully.");
        }

        /// <summary>
        /// Validates whether the specified class belongs to the given school.
        /// </summary>
        [HttpGet("{classId}/validate-ownership")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ValidateOwnership(string classId, [FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _classService.ValidateClassOwnershipAsync(schoolId, classId, cancellationToken);
            return Ok(result, "Class ownership validated successfully.");
        }
    }
}
