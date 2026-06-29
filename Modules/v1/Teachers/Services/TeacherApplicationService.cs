using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Schools.Models.Enums;
using SchoolManagement.Modules.v1.Teachers.Models.Dtos;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;

namespace SchoolManagement.Modules.v1.Teachers.Services
{
    public class TeacherApplicationService
    {
        private readonly ApplicationDbContext _context;

        public TeacherApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TeacherApplicationDto> CreateAsync(CreateTeacherApplicationDto request, CancellationToken cancellationToken = default)
        {
            var existingPending = await _context.TeacherApplications.AsNoTracking()
                .AnyAsync(x => x.SchoolId == request.SchoolId && x.ApplicationUserId == request.ApplicationUserId && x.Status == ReviewStatus.Pending, cancellationToken);

            if (existingPending) throw new ConflictException("A pending teacher application already exists.");

            var existing = await _context.TeacherApplications.AsNoTracking()
                .Where(x => x.SchoolId == request.SchoolId && x.ApplicationUserId == request.ApplicationUserId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            var entity = new TeacherApplication
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                ApplicationUserId = request.ApplicationUserId,
                AppliedSubjectText = request.AppliedSubjectText,
                Level = request.Level,
                Status = ReviewStatus.Pending,
                AttemptCount = (existing?.AttemptCount ?? 0) + 1,
                RejectionCount = existing?.RejectionCount ?? 0,
                CreatedByUserId = request.ApplicationUserId
            };

            _context.TeacherApplications.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<List<TeacherApplicationDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.TeacherApplications.AsNoTracking()
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<TeacherApplicationDto>> GetByUserAsync(string applicationUserId, CancellationToken cancellationToken = default)
        {
            return await _context.TeacherApplications.AsNoTracking()
                .Where(x => x.ApplicationUserId == applicationUserId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<TeacherApplicationDto> ApproveAsync(string teacherApplicationId, TeacherApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.TeacherApplications.FirstOrDefaultAsync(x => x.Id == teacherApplicationId, cancellationToken);
            if (entity == null) throw new NotFoundException("Teacher application not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending applications can be reviewed.");

            var teacher = await _context.Teachers.FirstOrDefaultAsync(x => x.SchoolId == entity.SchoolId && x.ApplicationUserId == entity.ApplicationUserId && !x.IsDeleted, cancellationToken);
            if (teacher == null)
            {
                teacher = new Teacher
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = entity.SchoolId,
                    ApplicationUserId = entity.ApplicationUserId,
                    Level = entity.Level,
                    ApprovedByUserId = request.ReviewedByUserId,
                    ApprovedAt = DateAndTime.NP,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedByUserId = request.ReviewedByUserId
                };

                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync(cancellationToken);
            }

            entity.Status = ReviewStatus.Approved;
            entity.RejectionReason = null;
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.ApprovedTeacherId = teacher.Id;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        public async Task<TeacherApplicationDto> RejectAsync(string teacherApplicationId, TeacherApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.TeacherApplications.FirstOrDefaultAsync(x => x.Id == teacherApplicationId, cancellationToken);
            if (entity == null) throw new NotFoundException("Teacher application not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending applications can be reviewed.");

            entity.Status = ReviewStatus.Rejected;
            entity.RejectionReason = request.RejectionReason;
            entity.RejectionCount += 1;
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        public Task<bool> ValidateApplicationOwnershipAsync(string schoolId, string teacherApplicationId, CancellationToken cancellationToken = default)
        {
            return _context.TeacherApplications.AsNoTracking()
                .AnyAsync(x => x.Id == teacherApplicationId && x.SchoolId == schoolId, cancellationToken);
        }

        private static TeacherApplicationDto MapDto(TeacherApplication x)
        {
            return new TeacherApplicationDto
            {
                TeacherApplicationId = x.Id,
                SchoolId = x.SchoolId,
                ApplicationUserId = x.ApplicationUserId,
                AppliedSubjectText = x.AppliedSubjectText,
                Level = x.Level,
                Status = x.Status,
                AttemptCount = x.AttemptCount,
                RejectionCount = x.RejectionCount,
                RejectionReason = x.RejectionReason,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAt = x.ReviewedAt,
                ApprovedTeacherId = x.ApprovedTeacherId
            };
        }
    }
}
