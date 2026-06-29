using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Services
{
    public class SchoolCodeRequestService
    {
        private readonly ApplicationDbContext _context;

        public SchoolCodeRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SchoolCodeChangeRequestDto> CreateAsync(string schoolId, string requestedByUserId, CreateSchoolCodeChangeRequestDto request, CancellationToken cancellationToken = default)
        {
            var school = await _context.Schools.AsNoTracking().FirstOrDefaultAsync(x => x.Id == schoolId && !x.IsDeleted, cancellationToken);
            if (school == null) throw new NotFoundException("School not found.");

            var pendingExists = await _context.SchoolCodeChangeRequests.AsNoTracking()
                .AnyAsync(x => x.SchoolId == schoolId && x.Status == ReviewStatus.Pending, cancellationToken);
            if (pendingExists) throw new ConflictException("Pending school code change request already exists.");

            var codeTaken = await _context.Schools.AsNoTracking().AnyAsync(x => x.SchoolCode == request.RequestedCode && !x.IsDeleted, cancellationToken);
            if (codeTaken) throw new ConflictException("Requested school code is already in use.");

            var entity = new SchoolCodeChangeRequest
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                RequestedByUserId = requestedByUserId,
                RequestedCode = request.RequestedCode.Trim(),
                Reason = request.Reason?.Trim(),
                Status = ReviewStatus.Pending,
                CreatedByUserId = requestedByUserId
            };

            _context.SchoolCodeChangeRequests.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity, school.SchoolCode);
        }

        public async Task<List<SchoolCodeChangeRequestDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            var currentCode = await _context.Schools.AsNoTracking().Where(x => x.Id == schoolId).Select(x => x.SchoolCode ?? string.Empty).FirstOrDefaultAsync(cancellationToken);

            return await _context.SchoolCodeChangeRequests.AsNoTracking()
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new SchoolCodeChangeRequestDto
                {
                    RequestId = x.Id,
                    SchoolId = x.SchoolId,
                    CurrentCode = currentCode,
                    RequestedCode = x.RequestedCode,
                    Reason = x.Reason ?? string.Empty,
                    Status = x.Status,
                    RequestedByUserId = x.RequestedByUserId,
                    ReviewedByUserId = x.ReviewedByUserId,
                    ReviewedAtUtc = x.ReviewedAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SchoolCodeChangeRequestDto>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SchoolCodeChangeRequests.AsNoTracking()
                .Where(x => x.Status == ReviewStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new SchoolCodeChangeRequestDto
                {
                    RequestId = x.Id,
                    SchoolId = x.SchoolId,
                    CurrentCode = x.School != null ? x.School.SchoolCode ?? string.Empty : string.Empty,
                    RequestedCode = x.RequestedCode,
                    Reason = x.Reason ?? string.Empty,
                    Status = x.Status,
                    RequestedByUserId = x.RequestedByUserId,
                    ReviewedByUserId = x.ReviewedByUserId,
                    ReviewedAtUtc = x.ReviewedAt
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<SchoolCodeChangeRequestDto> ReviewAsync(string requestId, string reviewedByUserId, ReviewSchoolCodeChangeRequestDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.SchoolCodeChangeRequests.FirstOrDefaultAsync(x => x.Id == requestId, cancellationToken);
            if (entity == null) throw new NotFoundException("School code change request not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending requests can be reviewed.");

            if (request.Action == ReviewStatus.Approved)
            {
                var codeTaken = await _context.Schools.AsNoTracking().AnyAsync(x => x.SchoolCode == entity.RequestedCode && x.Id != entity.SchoolId && !x.IsDeleted, cancellationToken);
                if (codeTaken) throw new ConflictException("Requested school code is already in use.");

                var school = await _context.Schools.FirstOrDefaultAsync(x => x.Id == entity.SchoolId && !x.IsDeleted, cancellationToken);
                if (school == null) throw new NotFoundException("School not found.");
                school.SchoolCode = entity.RequestedCode;
                school.UpdatedByUserId = reviewedByUserId;
                school.UpdatedAt = DateAndTime.NP;
            }

            entity.Status = request.Action;
            entity.ReviewRemarks = request.Remarks;
            entity.ReviewedByUserId = reviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.UpdatedByUserId = reviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            var currentCode = await _context.Schools.AsNoTracking().Where(x => x.Id == entity.SchoolId).Select(x => x.SchoolCode ?? string.Empty).FirstOrDefaultAsync(cancellationToken);
            return MapDto(entity, currentCode);
        }

        public Task<bool> ValidateRequestOwnershipAsync(string schoolId, string requestId, CancellationToken cancellationToken = default)
        {
            return _context.SchoolCodeChangeRequests.AsNoTracking()
                .AnyAsync(x => x.Id == requestId && x.SchoolId == schoolId, cancellationToken);
        }

        private static SchoolCodeChangeRequestDto MapDto(SchoolCodeChangeRequest x, string currentCode)
        {
            return new SchoolCodeChangeRequestDto
            {
                RequestId = x.Id,
                SchoolId = x.SchoolId,
                CurrentCode = currentCode,
                RequestedCode = x.RequestedCode,
                Reason = x.Reason ?? string.Empty,
                Status = x.Status,
                RequestedByUserId = x.RequestedByUserId,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAtUtc = x.ReviewedAt
            };
        }
    }
}
