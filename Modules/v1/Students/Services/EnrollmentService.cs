using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Students.Models.Dtos;
using SchoolManagement.Modules.v1.Students.Models.Entities;

namespace SchoolManagement.Modules.v1.Students.Services
{
    public class EnrollmentService
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EnrollmentDto>> GetByStudentAsync(string studentId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollment.AsNoTracking()
                .Where(x => x.StudentId == studentId)
                .OrderByDescending(x => x.StartDate)
                .Select(MapDto())
                .ToListAsync(cancellationToken);
        }

        public async Task<List<EnrollmentDto>> GetBySectionAsync(string schoolId, string academicYearId, string sectionId, CancellationToken cancellationToken = default)
        {
            return await _context.Enrollment.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.SectionId == sectionId)
                .OrderBy(x => x.RollNumber)
                .Select(MapDto())
                .ToListAsync(cancellationToken);
        }

        public async Task<EnrollmentDto> GetByIdAsync(string enrollmentId, CancellationToken cancellationToken = default)
        {
            var enrollment = await _context.Enrollment.AsNoTracking()
                .Where(x => x.Id == enrollmentId)
                .Select(MapDto())
                .FirstOrDefaultAsync(cancellationToken);

            if (enrollment == null) throw new NotFoundException("Enrollment not found.");
            return enrollment;
        }

        public async Task<EnrollmentDto> CreateAsync(EnrollmentUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            await ValidateReferencesAsync(request.SchoolId, request.AcademicYearId, request.AcademicClassId, request.SectionId, request.StudentId, cancellationToken);

            var existingActive = await _context.Enrollment.AsNoTracking()
                .AnyAsync(x => x.StudentId == request.StudentId && x.Status == Models.Enums.EnrollmentStatus.Active, cancellationToken);
            if (existingActive) throw new ConflictException("Student already has an active enrollment.");

            var entity = new Enrollment
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                StudentId = request.StudentId,
                AcademicClassId = request.AcademicClassId,
                SectionId = request.SectionId,
                RollNumber = request.RollNumber,
                StartDate = request.StartDate,
                Status = Models.Enums.EnrollmentStatus.Active,
                CreatedByUserId = actorUserId
            };

            _context.Enrollment.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<EnrollmentDto> UpdateAsync(string enrollmentId, EnrollmentUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Enrollment.FirstOrDefaultAsync(x => x.Id == enrollmentId, cancellationToken);
            if (entity == null) throw new NotFoundException("Enrollment not found.");

            await ValidateReferencesAsync(request.SchoolId, request.AcademicYearId, request.AcademicClassId, request.SectionId, request.StudentId, cancellationToken);

            entity.SchoolId = request.SchoolId;
            entity.AcademicYearId = request.AcademicYearId;
            entity.StudentId = request.StudentId;
            entity.AcademicClassId = request.AcademicClassId;
            entity.SectionId = request.SectionId;
            entity.RollNumber = request.RollNumber;
            entity.StartDate = request.StartDate;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<EnrollmentDto> UpdateStatusAsync(string enrollmentId, UpdateEnrollmentStatusDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Enrollment.FirstOrDefaultAsync(x => x.Id == enrollmentId, cancellationToken);
            if (entity == null) throw new NotFoundException("Enrollment not found.");

            entity.Status = request.Status;
            entity.EndDate = request.EndDate;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public Task<bool> ValidateEnrollmentOwnershipAsync(string schoolId, string enrollmentId, CancellationToken cancellationToken = default)
        {
            return _context.Enrollment.AsNoTracking()
                .AnyAsync(x => x.Id == enrollmentId && x.SchoolId == schoolId, cancellationToken);
        }

        private async Task ValidateReferencesAsync(string schoolId, string academicYearId, string academicClassId, string? sectionId, string studentId, CancellationToken cancellationToken)
        {
            var studentExists = await _context.Students.AsNoTracking().AnyAsync(x => x.Id == studentId && x.SchoolId == schoolId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (!studentExists) throw new NotFoundException("Student not found.");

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

        private static System.Linq.Expressions.Expression<Func<Enrollment, EnrollmentDto>> MapDto()
        {
            return x => new EnrollmentDto
            {
                EnrollmentId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                StudentId = x.StudentId,
                AcademicClassId = x.AcademicClassId,
                SectionId = x.SectionId,
                RollNumber = x.RollNumber,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Status = x.Status
            };
        }
    }
}
