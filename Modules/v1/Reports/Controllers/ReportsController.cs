using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Reports.Models.Dtos;
using SchoolManagement.Modules.v1.Reports.Services;

namespace SchoolManagement.Modules.v1.Reports.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/reports")]
    [Authorize]
    public class ReportsController : BaseController
    {
        private readonly ReportService _reportService;

        public ReportsController(ReportService reportService, UserManager<ApplicationUser> userManager)
            : base(userManager)
        {
            _reportService = reportService;
        }

        /// <summary>
        /// Student enrollment report showing total counts and enrollment breakdown by class.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">Optional academic year filter.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A StudentReportDto with total enrollment per class, active/inactive/graduated counts.</returns>
        [HttpGet("students")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<StudentReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStudentReport([FromQuery] string schoolId, [FromQuery] string? academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetStudentReportAsync(schoolId, academicYearId, cancellationToken);
            return Ok(result, "Student report generated successfully.");
        }

        /// <summary>
        /// Attendance report for a school, optionally filtered by date range.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="fromDate">Optional start date filter (inclusive).</param>
        /// <param name="toDate">Optional end date filter (inclusive).</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>An AttendanceReportDto with overall attendance % and per-class breakdown.</returns>
        [HttpGet("attendance")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<AttendanceReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAttendanceReport([FromQuery] string schoolId, [FromQuery] DateOnly? fromDate, [FromQuery] DateOnly? toDate, CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetAttendanceReportAsync(schoolId, fromDate, toDate, cancellationToken);
            return Ok(result, "Attendance report generated successfully.");
        }

        /// <summary>
        /// Fee collection report showing total dues, collections, and outstanding by fee head.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">The academic year to report on.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A FeeCollectionReportDto with collection % and per-fee-head breakdown.</returns>
        [HttpGet("fees")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<FeeCollectionReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetFeeReport([FromQuery] string schoolId, [FromQuery] string academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetFeeCollectionReportAsync(schoolId, academicYearId, cancellationToken);
            return Ok(result, "Fee collection report generated successfully.");
        }

        /// <summary>
        /// Exam results report for a specific exam section, with subject-wise average/highest/lowest marks.
        /// </summary>
        /// <param name="examSectionId">The unique identifier of the exam section.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>An ExamResultReportDto with per-subject average, highest, and lowest marks.</returns>
        [HttpGet("exam-results")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Teacher)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<ExamResultReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetExamResultReport([FromQuery] string examSectionId, CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetExamResultReportAsync(examSectionId, cancellationToken);
            return Ok(result, "Exam result report generated successfully.");
        }

        /// <summary>
        /// Library report showing total books, issued, overdue, and most-borrowed books.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A LibraryReportDto with book inventory and borrowing stats.</returns>
        [HttpGet("library")]
        [Authorize(Roles = RoleNames.SchoolReaders + "," + RoleNames.Librarian)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<LibraryReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLibraryReport([FromQuery] string schoolId, CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetLibraryReportAsync(schoolId, cancellationToken);
            return Ok(result, "Library report generated successfully.");
        }

        /// <summary>
        /// Teacher workload report showing subject and section assignments per teacher.
        /// </summary>
        /// <param name="schoolId">The unique identifier of the school.</param>
        /// <param name="academicYearId">Optional academic year filter.</param>
        /// <param name="cancellationToken">A cancellation token.</param>
        /// <returns>A TeacherWorkloadReportDto with per-teacher subject load and section count.</returns>
        [HttpGet("teachers/workload")]
        [Authorize(Roles = RoleNames.SchoolReaders)]
        [Produces("application/json")]
        [ProducesResponseType(typeof(ApiResponse<TeacherWorkloadReportDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTeacherWorkloadReport([FromQuery] string schoolId, [FromQuery] string? academicYearId, CancellationToken cancellationToken = default)
        {
            var result = await _reportService.GetTeacherWorkloadReportAsync(schoolId, academicYearId, cancellationToken);
            return Ok(result, "Teacher workload report generated successfully.");
        }
    }
}
