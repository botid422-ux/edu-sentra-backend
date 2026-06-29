using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Dashboards.Models.Dtos;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Dashboards.Services
{
    public class SchoolAdminService
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SchoolAdminService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<SchoolAdminDashboardDto> GetSchoolAdminDashboardAsync(ApplicationUser user, string? schoolId, CancellationToken cancellationToken = default)
        {
            if (user == null) { throw new ForbiddenException("Unauthorized access."); }

            var isSchoolAdmin = await _userManager.IsInRoleAsync(user, "schooladmin");
            var isSuperAdmin = await _userManager.IsInRoleAsync(user, "superadmin");

            if (!isSchoolAdmin && !isSuperAdmin)
            {
                throw new ForbiddenException("You do not have permission to access this dashboard.");
            }

            string resolvedSchoolId;
            string schoolName;
            string? schoolPublicId;
            string? cityName;
            bool isSchoolEmailVerified;
            bool isSchoolActive;

            if (isSchoolAdmin)
            {
                var schoolInfo = await _context.SchoolAdmins
                    .AsNoTracking()
                    .Where(x => x.ApplicationUserId == user.Id && x.IsActive)
                    .Select(x => new
                    {
                        x.SchoolId,
                        SchoolName = x.School != null ? x.School.Name : string.Empty,
                        SchoolPublicId = x.School != null ? x.School.PublicId : null,
                        CityName = x.School != null && x.School.City != null ? x.School.City.Name : null,
                        IsSchoolEmailVerified = x.School != null && x.School.EmailConfirmed,
                        IsSchoolActive = x.School != null && x.School.Status == SchoolStatus.Active
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (schoolInfo == null)
                {
                    throw new NotFoundException("School information not found for the school admin.");
                }

                resolvedSchoolId = schoolInfo.SchoolId;
                schoolName = schoolInfo.SchoolName;
                schoolPublicId = schoolInfo.SchoolPublicId;
                cityName = schoolInfo.CityName;
                isSchoolEmailVerified = schoolInfo.IsSchoolEmailVerified;
                isSchoolActive = schoolInfo.IsSchoolActive;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(schoolId))
                {
                    throw new ValidationException("SchoolId is required for superadmin.");
                }

                var schoolInfo = await _context.Schools
                    .AsNoTracking()
                    .Where(x => x.Id == schoolId && !x.IsDeleted)
                    .Select(x => new
                    {
                        x.Id,
                        SchoolName = x.Name,
                        SchoolPublicId = x.PublicId,
                        CityName = x.City != null ? x.City.Name : null,
                        IsSchoolEmailVerified = x.EmailConfirmed,
                        IsSchoolActive = x.Status == SchoolStatus.Active
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (schoolInfo == null)
                {
                    throw new NotFoundException("School not found.");
                }

                resolvedSchoolId = schoolInfo.Id;
                schoolName = schoolInfo.SchoolName;
                schoolPublicId = schoolInfo.SchoolPublicId;
                cityName = schoolInfo.CityName;
                isSchoolEmailVerified = schoolInfo.IsSchoolEmailVerified;
                isSchoolActive = schoolInfo.IsSchoolActive;
            }


            var totalStudents = await _context.Students.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.IsActive && !x.IsDeleted, cancellationToken);

            var totalTeachers = await _context.Teachers.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.IsActive && !x.IsDeleted, cancellationToken);

            var totalGuardians = await _context.Guardians.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.IsActive && !x.IsDeleted, cancellationToken);

            var totalClasses = await _context.AcademicClasses.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.IsActive, cancellationToken);

            var totalSections = await _context.Sections.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.IsActive, cancellationToken);

            var totalSubjects = await _context.Subjects.AsNoTracking()
                .Where(x => x.SchoolId == resolvedSchoolId && x.IsActive)
                .Select(x => x.Name)
                .Distinct()
                .CountAsync(cancellationToken);

            var pendingStudentApplications = await _context.StudentApplications.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.Status == ReviewStatus.Pending, cancellationToken);

            var pendingTeacherApplications = await _context.TeacherApplications.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.Status == ReviewStatus.Pending, cancellationToken);

            var pendingGuardianApplications = await _context.GuardianApplications.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.Status == ReviewStatus.Pending, cancellationToken);

            var pendingSchoolAdminRequests = await _context.SchoolAdminRequests.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && x.Status == ReviewStatus.Pending, cancellationToken);

            var pendingNotices = await _context.Notices.AsNoTracking()
                .CountAsync(x => x.SchoolId == resolvedSchoolId && !x.IsDeleted && !x.IsPublished, cancellationToken);

            var recentStudents = await _context.Students.AsNoTracking()
                .Where(x => x.SchoolId == resolvedSchoolId && x.IsActive && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new SchoolAdminRecentStudentDto
                {
                    StudentId = x.Id,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber : null,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    AcademicClassName = x.Enrollments.OrderByDescending(e => e.CreatedAt).Select(e => e.AcademicClass != null ? e.AcademicClass.Name : null).FirstOrDefault(),
                    SectionName = x.Enrollments.OrderByDescending(e => e.CreatedAt).Select(e => e.Section != null ? e.Section.Name : null).FirstOrDefault(),
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var recentTeachers = await _context.Teachers.AsNoTracking()
                .Where(x => x.SchoolId == resolvedSchoolId && x.IsActive && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new SchoolAdminRecentTeacherDto
                {
                    TeacherId = x.Id,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber : null,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    IsHeadTeacher = false,
                    IsLibrarian = false,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var recentStudentApplications = await _context.StudentApplications.AsNoTracking()
                .Where(x => x.SchoolId == resolvedSchoolId && x.Status == ReviewStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new SchoolAdminPendingStudentApplicationDto
                {
                    ApplicationId = x.Id,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber : null,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    ApplyingForClassName = x.AcademicClass != null ? x.AcademicClass.Name : null,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var recentTeacherApplications = await _context.TeacherApplications.AsNoTracking()
                .Where(x => x.SchoolId == resolvedSchoolId && x.Status == ReviewStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new SchoolAdminPendingTeacherApplicationDto
                {
                    ApplicationId = x.Id,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber : null,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    SubjectSpecialization = x.AppliedSubjectText,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var recentGuardianApplications = await _context.GuardianApplications.AsNoTracking()
                .Where(x => x.SchoolId == resolvedSchoolId && x.Status == ReviewStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new SchoolAdminPendingGuardianApplicationDto
                {
                    ApplicationId = x.Id,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber : null,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var recentNotices = await _context.Notices.AsNoTracking()
                .Where(x => x.SchoolId == resolvedSchoolId && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Take(10)
                .Select(x => new SchoolAdminRecentNoticeDto
                {
                    NoticeId = x.Id,
                    Title = x.Title,
                    IsPublished = x.IsPublished,
                    PublishedAt = x.PublishedAt,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            return new SchoolAdminDashboardDto
            {
                SchoolId = resolvedSchoolId,
                SchoolName = schoolName,
                SchoolPublicId = schoolPublicId,
                CityName = cityName,
                IsSchoolEmailVerified = isSchoolEmailVerified,
                IsSchoolActive = isSchoolActive,
                TotalStudents = totalStudents,
                TotalTeachers = totalTeachers,
                TotalGuardians = totalGuardians,
                TotalClasses = totalClasses,
                TotalSections = totalSections,
                TotalSubjects = totalSubjects,
                PendingStudentApplications = pendingStudentApplications,
                PendingTeacherApplications = pendingTeacherApplications,
                PendingGuardianApplications = pendingGuardianApplications,
                PendingSchoolAdminRequests = pendingSchoolAdminRequests,
                PendingNotices = pendingNotices,
                RecentStudents = recentStudents,
                RecentTeachers = recentTeachers,
                RecentStudentApplications = recentStudentApplications,
                RecentTeacherApplications = recentTeacherApplications,
                RecentGuardianApplications = recentGuardianApplications,
                RecentNotices = recentNotices
            };
        }



    }
}
