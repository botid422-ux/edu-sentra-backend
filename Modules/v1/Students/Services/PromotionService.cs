using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Students.Models.Dtos;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Enums;

namespace SchoolManagement.Modules.v1.Students.Services
{
    public class PromotionService
    {
        private readonly ApplicationDbContext _context;

        public PromotionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PromotionRecordDto> PromoteAsync(PromoteStudentDto request, CancellationToken cancellationToken = default)
        {
            var fromEnrollment = await _context.Enrollment.FirstOrDefaultAsync(x => x.Id == request.FromEnrollmentId, cancellationToken);
            if (fromEnrollment == null) throw new NotFoundException("Source enrollment not found.");
            if (fromEnrollment.StudentId != request.StudentId) throw new ConflictException("Source enrollment does not belong to provided student.");
            if (fromEnrollment.Status != EnrollmentStatus.Active) throw new ConflictException("Only active enrollment can be promoted.");

            var yearExists = await _context.AcademicYears.AsNoTracking().AnyAsync(x => x.Id == request.ToAcademicYearId && x.SchoolId == request.SchoolId && !x.IsDeleted, cancellationToken);
            if (!yearExists) throw new NotFoundException("Target academic year not found.");

            var classExists = await _context.AcademicClasses.AsNoTracking().AnyAsync(x => x.Id == request.ToAcademicClassId && x.SchoolId == request.SchoolId && x.AcademicYearId == request.ToAcademicYearId && x.IsActive, cancellationToken);
            if (!classExists) throw new NotFoundException("Target academic class not found.");

            if (!string.IsNullOrWhiteSpace(request.ToSectionId))
            {
                var sectionExists = await _context.Sections.AsNoTracking().AnyAsync(x => x.Id == request.ToSectionId && x.SchoolId == request.SchoolId && x.AcademicYearId == request.ToAcademicYearId && x.AcademicClassId == request.ToAcademicClassId && x.IsActive, cancellationToken);
                if (!sectionExists) throw new NotFoundException("Target section not found.");
            }

            fromEnrollment.Status = request.Outcome == PromotionOutcomeType.Promoted ? EnrollmentStatus.Promoted : EnrollmentStatus.Repeated;
            fromEnrollment.EndDate = DateOnly.FromDateTime(DateAndTime.NP);
            fromEnrollment.UpdatedByUserId = request.PromotedByUserId;
            fromEnrollment.UpdatedAt = DateAndTime.NP;

            var newEnrollment = new Enrollment
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.ToAcademicYearId,
                StudentId = request.StudentId,
                AcademicClassId = request.ToAcademicClassId,
                SectionId = request.ToSectionId,
                RollNumber = request.NewRollNumber,
                StartDate = DateOnly.FromDateTime(DateAndTime.NP),
                Status = EnrollmentStatus.Active,
                CreatedByUserId = request.PromotedByUserId
            };

            var record = new PromotionRecord
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                StudentId = request.StudentId,
                FromEnrollmentId = request.FromEnrollmentId,
                ToAcademicYearId = request.ToAcademicYearId,
                ToAcademicClassId = request.ToAcademicClassId,
                ToSectionId = request.ToSectionId,
                NewRollNumber = request.NewRollNumber,
                Outcome = request.Outcome,
                PromotedByUserId = request.PromotedByUserId,
                PromotedAt = DateAndTime.NP,
                Remarks = request.Remarks,
                CreatedByUserId = request.PromotedByUserId
            };

            _context.Enrollment.Add(newEnrollment);
            _context.PromotionRecords.Add(record);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(record);
        }

        public async Task<List<PromotionRecordDto>> GetByStudentAsync(string studentId, CancellationToken cancellationToken = default)
        {
            return await _context.PromotionRecords.AsNoTracking()
                .Where(x => x.StudentId == studentId)
                .OrderByDescending(x => x.PromotedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<PromotionRecordDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.PromotionRecords.AsNoTracking()
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.PromotedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<PromotionRecordDto> GetByIdAsync(string promotionRecordId, CancellationToken cancellationToken = default)
        {
            var record = await _context.PromotionRecords.AsNoTracking()
                .Where(x => x.Id == promotionRecordId)
                .Select(x => MapDto(x))
                .FirstOrDefaultAsync(cancellationToken);

            if (record == null) throw new NotFoundException("Promotion record not found.");
            return record;
        }

        public Task<bool> ValidatePromotionOwnershipAsync(string schoolId, string promotionRecordId, CancellationToken cancellationToken = default)
        {
            return _context.PromotionRecords.AsNoTracking().AnyAsync(x => x.Id == promotionRecordId && x.SchoolId == schoolId, cancellationToken);
        }

        private static PromotionRecordDto MapDto(PromotionRecord x)
        {
            return new PromotionRecordDto
            {
                PromotionRecordId = x.Id,
                SchoolId = x.SchoolId,
                StudentId = x.StudentId,
                FromEnrollmentId = x.FromEnrollmentId,
                ToAcademicYearId = x.ToAcademicYearId,
                ToAcademicClassId = x.ToAcademicClassId,
                ToSectionId = x.ToSectionId,
                NewRollNumber = x.NewRollNumber,
                Outcome = x.Outcome,
                PromotedByUserId = x.PromotedByUserId,
                PromotedAt = x.PromotedAt,
                Remarks = x.Remarks
            };
        }
    }
}
