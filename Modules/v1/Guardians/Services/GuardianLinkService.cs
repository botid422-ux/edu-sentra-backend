using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Guardians.Models.Dtos;
using SchoolManagement.Modules.v1.Guardians.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Guardians.Services
{
    public class GuardianLinkService
    {
        private readonly ApplicationDbContext _context;

        public GuardianLinkService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GuardianLinkDto>> GetGuardianLinksAsync(string guardianId, CancellationToken cancellationToken = default)
        {
            return await _context.GuardianStudentLinks.AsNoTracking()
                .Where(x => x.GuardianId == guardianId && x.IsActive)
                .OrderByDescending(x => x.IsPrimary)
                .ThenByDescending(x => x.CreatedAt)
                .Select(x => MapLinkDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<GuardianLinkDto> CreateLinkAsync(CreateGuardianLinkDto request, CancellationToken cancellationToken = default)
        {
            var exists = await _context.GuardianStudentLinks.AsNoTracking()
                .AnyAsync(x => x.GuardianId == request.GuardianId && x.StudentId == request.StudentId && x.GuardianRelationshipTypeId == request.GuardianRelationshipTypeId && x.IsActive, cancellationToken);
            if (exists) throw new ConflictException("Guardian link already exists.");

            var entity = new GuardianStudentLink
            {
                Id = Guid.NewGuid().ToString(),
                GuardianId = request.GuardianId,
                StudentId = request.StudentId,
                GuardianRelationshipTypeId = request.GuardianRelationshipTypeId,
                IsPrimary = request.IsPrimary,
                IsActive = true,
                ApprovedByUserId = request.ApprovedByUserId,
                ApprovedAt = DateAndTime.NP,
                CreatedByUserId = request.ApprovedByUserId
            };

            _context.GuardianStudentLinks.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapLinkDto(entity);
        }

        public async Task RemoveLinkAsync(string guardianStudentLinkId, string removedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GuardianStudentLinks.FirstOrDefaultAsync(x => x.Id == guardianStudentLinkId && x.IsActive, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian link not found.");

            entity.IsActive = false;
            entity.UpdatedByUserId = removedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<GuardianLinkDto> SetPrimaryLinkAsync(string guardianStudentLinkId, string updatedByUserId, CancellationToken cancellationToken = default)
        {
            var target = await _context.GuardianStudentLinks.FirstOrDefaultAsync(x => x.Id == guardianStudentLinkId && x.IsActive, cancellationToken);
            if (target == null) throw new NotFoundException("Guardian link not found.");

            var links = await _context.GuardianStudentLinks
                .Where(x => x.GuardianId == target.GuardianId && x.StudentId == target.StudentId && x.IsActive)
                .ToListAsync(cancellationToken);

            foreach (var link in links)
            {
                link.IsPrimary = link.Id == target.Id;
                link.UpdatedByUserId = updatedByUserId;
                link.UpdatedAt = DateAndTime.NP;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return MapLinkDto(target);
        }

        public async Task<GuardianLinkRequestDto> CreateLinkRequestAsync(CreateGuardianLinkRequestDto request, string requestedByUserId, CancellationToken cancellationToken = default)
        {
            var pendingExists = await _context.GuardianStudentLinkRequests.AsNoTracking()
                .AnyAsync(x => x.GuardianId == request.GuardianId && x.StudentId == request.StudentId && x.GuardianRelationshipTypeId == request.GuardianRelationshipTypeId && x.Status == ReviewStatus.Pending, cancellationToken);
            if (pendingExists) throw new ConflictException("Pending link request already exists.");

            var entity = new GuardianStudentLinkRequest
            {
                Id = Guid.NewGuid().ToString(),
                GuardianId = request.GuardianId,
                StudentId = request.StudentId,
                GuardianRelationshipTypeId = request.GuardianRelationshipTypeId,
                Status = ReviewStatus.Pending,
                CreatedByUserId = requestedByUserId
            };

            _context.GuardianStudentLinkRequests.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapLinkRequestDto(entity);
        }

        public async Task<List<GuardianLinkRequestDto>> GetPendingLinkRequestsBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.GuardianStudentLinkRequests.AsNoTracking()
                .Where(x => x.Status == ReviewStatus.Pending
                         && x.Guardian != null
                         && x.Guardian.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapLinkRequestDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<GuardianLinkRequestDto> ApproveLinkRequestAsync(string guardianStudentLinkRequestId, GuardianLinkRequestReviewDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GuardianStudentLinkRequests.FirstOrDefaultAsync(x => x.Id == guardianStudentLinkRequestId, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian link request not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending requests can be reviewed.");

            var linkExists = await _context.GuardianStudentLinks.AsNoTracking()
                .AnyAsync(x => x.GuardianId == entity.GuardianId && x.StudentId == entity.StudentId && x.GuardianRelationshipTypeId == entity.GuardianRelationshipTypeId && x.IsActive, cancellationToken);

            if (!linkExists)
            {
                _context.GuardianStudentLinks.Add(new GuardianStudentLink
                {
                    Id = Guid.NewGuid().ToString(),
                    GuardianId = entity.GuardianId,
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
            entity.RejectionReason = null;
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapLinkRequestDto(entity);
        }

        public async Task<GuardianLinkRequestDto> RejectLinkRequestAsync(string guardianStudentLinkRequestId, GuardianLinkRequestReviewDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GuardianStudentLinkRequests.FirstOrDefaultAsync(x => x.Id == guardianStudentLinkRequestId, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian link request not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending requests can be reviewed.");

            entity.Status = ReviewStatus.Rejected;
            entity.RejectionReason = request.RejectionReason;
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapLinkRequestDto(entity);
        }

        private static GuardianLinkDto MapLinkDto(GuardianStudentLink x)
        {
            return new GuardianLinkDto
            {
                GuardianStudentLinkId = x.Id,
                GuardianId = x.GuardianId,
                StudentId = x.StudentId,
                GuardianRelationshipTypeId = x.GuardianRelationshipTypeId,
                IsPrimary = x.IsPrimary,
                IsActive = x.IsActive,
                ApprovedByUserId = x.ApprovedByUserId,
                ApprovedAt = x.ApprovedAt
            };
        }

        private static GuardianLinkRequestDto MapLinkRequestDto(GuardianStudentLinkRequest x)
        {
            return new GuardianLinkRequestDto
            {
                GuardianStudentLinkRequestId = x.Id,
                GuardianId = x.GuardianId,
                StudentId = x.StudentId,
                GuardianRelationshipTypeId = x.GuardianRelationshipTypeId,
                Status = x.Status,
                RejectionReason = x.RejectionReason,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAt = x.ReviewedAt
            };
        }
    }
}
