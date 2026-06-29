using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Schools.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Dtos;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Enums;

namespace SchoolManagement.Modules.v1.Students.Services
{
    public class StudentApplicationService
    {
        private readonly ApplicationDbContext _context;

        public StudentApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<StudentApplicationDto> CreateAsync(CreateStudentApplicationDto request, CancellationToken cancellationToken = default)
        {
            var pendingExists = await _context.StudentApplications.AsNoTracking()
                .AnyAsync(x => x.SchoolId == request.SchoolId && x.ApplicationUserId == request.ApplicationUserId && x.Status == ReviewStatus.Pending, cancellationToken);
            if (pendingExists) throw new ConflictException("A pending student application already exists.");

            await EnsureAcademicReferencesAsync(request.SchoolId, request.AcademicYearId, request.AcademicClassId, null, cancellationToken);

            var entity = new StudentApplication
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                ApplicationUserId = request.ApplicationUserId,
                AcademicYearId = request.AcademicYearId,
                AcademicClassId = request.AcademicClassId,
                Status = ReviewStatus.Pending,
                AttemptCount = 1,
                RejectionCount = 0,
                CreatedByUserId = request.ApplicationUserId
            };

            _context.StudentApplications.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<List<StudentApplicationDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.StudentApplications.AsNoTracking()
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<StudentApplicationDto>> GetByUserAsync(string applicationUserId, CancellationToken cancellationToken = default)
        {
            return await _context.StudentApplications.AsNoTracking()
                .Where(x => x.ApplicationUserId == applicationUserId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<StudentApplicationDto> GetByIdAsync(string studentApplicationId, CancellationToken cancellationToken = default)
        {
            var app = await _context.StudentApplications.AsNoTracking()
                .Where(x => x.Id == studentApplicationId)
                .Select(x => MapDto(x))
                .FirstOrDefaultAsync(cancellationToken);

            if (app == null) throw new NotFoundException("Student application not found.");
            return app;
        }

        public async Task<StudentApplicationDto> ApproveAsync(string studentApplicationId, ReviewStudentApplicationDto request, CancellationToken cancellationToken = default)
        {
            var app = await _context.StudentApplications.FirstOrDefaultAsync(x => x.Id == studentApplicationId, cancellationToken);
            if (app == null) throw new NotFoundException("Student application not found.");
            if (app.Status != ReviewStatus.Pending) throw new ConflictException("Only pending applications can be reviewed.");

            if (!string.IsNullOrWhiteSpace(request.AcademicYearId)) app.AcademicYearId = request.AcademicYearId;
            if (!string.IsNullOrWhiteSpace(request.AcademicClassId)) app.AcademicClassId = request.AcademicClassId;

            await EnsureAcademicReferencesAsync(app.SchoolId, app.AcademicYearId, app.AcademicClassId, request.SectionId, cancellationToken);

            var student = await _context.Students.FirstOrDefaultAsync(x => x.SchoolId == app.SchoolId && x.ApplicationUserId == app.ApplicationUserId && !x.IsDeleted, cancellationToken);
            if (student == null)
            {
                student = new Student
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = app.SchoolId,
                    ApplicationUserId = app.ApplicationUserId,
                    AdmissionNumber = request.AdmissionNumber,
                    ApprovedByUserId = request.ReviewedByUserId,
                    ApprovedAt = DateAndTime.NP,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedByUserId = request.ReviewedByUserId
                };

                _context.Students.Add(student);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var activeEnrollmentExists = await _context.Enrollment.AsNoTracking()
                .AnyAsync(x => x.StudentId == student.Id && x.Status == EnrollmentStatus.Active, cancellationToken);

            if (!activeEnrollmentExists)
            {
                _context.Enrollment.Add(new Enrollment
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = app.SchoolId,
                    AcademicYearId = app.AcademicYearId,
                    StudentId = student.Id,
                    AcademicClassId = app.AcademicClassId,
                    SectionId = request.SectionId,
                    RollNumber = request.RollNumber,
                    StartDate = request.StartDate ?? DateOnly.FromDateTime(DateAndTime.NP),
                    Status = EnrollmentStatus.Active,
                    CreatedByUserId = request.ReviewedByUserId
                });
            }

            app.Status = ReviewStatus.Approved;
            app.RejectionReason = null;
            app.ReviewedByUserId = request.ReviewedByUserId;
            app.ReviewedAt = DateAndTime.NP;
            app.ApprovedStudentId = student.Id;
            app.UpdatedByUserId = request.ReviewedByUserId;
            app.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(app);
        }

        public async Task<StudentApplicationDto> RejectAsync(string studentApplicationId, ReviewStudentApplicationDto request, CancellationToken cancellationToken = default)
        {
            var app = await _context.StudentApplications.FirstOrDefaultAsync(x => x.Id == studentApplicationId, cancellationToken);
            if (app == null) throw new NotFoundException("Student application not found.");
            if (app.Status != ReviewStatus.Pending) throw new ConflictException("Only pending applications can be reviewed.");
            if (string.IsNullOrWhiteSpace(request.RejectionReason)) throw new ConflictException("Rejection reason is required.");

            app.Status = ReviewStatus.Rejected;
            app.RejectionReason = request.RejectionReason;
            app.RejectionCount += 1;
            app.ReviewedByUserId = request.ReviewedByUserId;
            app.ReviewedAt = DateAndTime.NP;
            app.UpdatedByUserId = request.ReviewedByUserId;
            app.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(app);
        }

        public Task<bool> ValidateApplicationOwnershipAsync(string schoolId, string studentApplicationId, CancellationToken cancellationToken = default)
        {
            return _context.StudentApplications.AsNoTracking()
                .AnyAsync(x => x.Id == studentApplicationId && x.SchoolId == schoolId, cancellationToken);
        }

        private async Task EnsureAcademicReferencesAsync(string schoolId, string academicYearId, string academicClassId, string? sectionId, CancellationToken cancellationToken)
        {
            var yearExists = await _context.AcademicYears.AsNoTracking().AnyAsync(x => x.Id == academicYearId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
            if (!yearExists) throw new NotFoundException("Academic year not found.");

            var classExists = await _context.AcademicClasses.AsNoTracking().AnyAsync(x => x.Id == academicClassId && x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.IsActive, cancellationToken);
            if (!classExists) throw new NotFoundException("Academic class not found.");

            if (!string.IsNullOrWhiteSpace(sectionId))
            {
                var sectionExists = await _context.Sections.AsNoTracking().AnyAsync(x => x.Id == sectionId && x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.AcademicClassId == academicClassId && x.IsActive, cancellationToken);
                if (!sectionExists) throw new NotFoundException("Section not found.");
            }
        }

        private static StudentApplicationDto MapDto(StudentApplication x)
        {
            return new StudentApplicationDto
            {
                StudentApplicationId = x.Id,
                SchoolId = x.SchoolId,
                ApplicationUserId = x.ApplicationUserId,
                AcademicYearId = x.AcademicYearId,
                AcademicClassId = x.AcademicClassId,
                Status = x.Status,
                AttemptCount = x.AttemptCount,
                RejectionCount = x.RejectionCount,
                RejectionReason = x.RejectionReason,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAt = x.ReviewedAt,
                ApprovedStudentId = x.ApprovedStudentId
            };
        }
    }
}
