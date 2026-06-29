using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Guardians.Models.Dtos;
using SchoolManagement.Modules.v1.Guardians.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Guardians.Services
{
    public class GuardianApplicationService
    {
        private readonly ApplicationDbContext _context;

        public GuardianApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GuardianApplicationDto> CreateAsync(CreateGuardianApplicationDto request, CancellationToken cancellationToken = default)
        {
            var exists = await _context.GuardianApplications.AsNoTracking()
                .AnyAsync(x => x.SchoolId == request.SchoolId && x.ApplicationUserId == request.ApplicationUserId && x.StudentId == request.StudentId && x.Status == ReviewStatus.Pending, cancellationToken);
            if (exists) throw new ConflictException("A pending guardian application already exists.");

            var entity = new GuardianApplication
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                ApplicationUserId = request.ApplicationUserId,
                StudentId = request.StudentId,
                GuardianRelationshipTypeId = request.GuardianRelationshipTypeId,
                Status = ReviewStatus.Pending,
                CreatedByUserId = request.ApplicationUserId
            };

            _context.GuardianApplications.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<List<GuardianApplicationDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.GuardianApplications.AsNoTracking()
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<GuardianApplicationDto>> GetByUserAsync(string applicationUserId, CancellationToken cancellationToken = default)
        {
            return await _context.GuardianApplications.AsNoTracking()
                .Where(x => x.ApplicationUserId == applicationUserId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<GuardianApplicationDto> ApproveAsync(string guardianApplicationId, GuardianApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GuardianApplications.FirstOrDefaultAsync(x => x.Id == guardianApplicationId, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian application not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending applications can be reviewed.");

            var guardian = await _context.Guardians.FirstOrDefaultAsync(x => x.SchoolId == entity.SchoolId && x.ApplicationUserId == entity.ApplicationUserId && !x.IsDeleted, cancellationToken);
            if (guardian == null)
            {
                guardian = new Guardian
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = entity.SchoolId,
                    ApplicationUserId = entity.ApplicationUserId,
                    ApprovedByUserId = request.ReviewedByUserId,
                    ApprovedAt = DateAndTime.NP,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedByUserId = request.ReviewedByUserId
                };

                _context.Guardians.Add(guardian);
                await _context.SaveChangesAsync(cancellationToken);
            }

            var linkExists = await _context.GuardianStudentLinks.AsNoTracking()
                .AnyAsync(x => x.GuardianId == guardian.Id && x.StudentId == entity.StudentId && x.GuardianRelationshipTypeId == entity.GuardianRelationshipTypeId && x.IsActive, cancellationToken);

            if (!linkExists)
            {
                _context.GuardianStudentLinks.Add(new GuardianStudentLink
                {
                    Id = Guid.NewGuid().ToString(),
                    GuardianId = guardian.Id,
                    StudentId = entity.StudentId,
                    GuardianRelationshipTypeId = entity.GuardianRelationshipTypeId,
                    IsPrimary = false,
                    IsActive = true,
                    ApprovedByUserId = request.ReviewedByUserId,
                    ApprovedAt = DateAndTime.NP,
                    CreatedByUserId = request.ReviewedByUserId
                });
            }

            entity.Status = ReviewStatus.Approved;
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.RejectionReason = null;
            entity.ApprovedGuardianId = guardian.Id;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<GuardianApplicationDto> RejectAsync(string guardianApplicationId, GuardianApplicationReviewDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GuardianApplications.FirstOrDefaultAsync(x => x.Id == guardianApplicationId, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian application not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending applications can be reviewed.");

            entity.Status = ReviewStatus.Rejected;
            entity.RejectionReason = request.RejectionReason;
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        public Task<bool> ValidateApplicationOwnershipAsync(string schoolId, string guardianApplicationId, CancellationToken cancellationToken = default)
        {
            return _context.GuardianApplications.AsNoTracking()
                .AnyAsync(x => x.Id == guardianApplicationId && x.SchoolId == schoolId, cancellationToken);
        }

        private static GuardianApplicationDto MapDto(GuardianApplication x)
        {
            return new GuardianApplicationDto
            {
                GuardianApplicationId = x.Id,
                SchoolId = x.SchoolId,
                ApplicationUserId = x.ApplicationUserId,
                StudentId = x.StudentId,
                GuardianRelationshipTypeId = x.GuardianRelationshipTypeId,
                Status = x.Status,
                RejectionReason = x.RejectionReason,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAt = x.ReviewedAt,
                ApprovedGuardianId = x.ApprovedGuardianId
            };
        }
    }
}
