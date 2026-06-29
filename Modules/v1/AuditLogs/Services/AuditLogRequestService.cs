using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.AuditLogs.Models.Dtos;
using SchoolManagement.Modules.v1.AuditLogs.Models.Entities;
using SchoolManagement.Modules.v1.AuditLogs.Models.Enums;

namespace SchoolManagement.Modules.v1.AuditLogs.Services
{
    public class AuditLogRequestService
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<AuditLogAccessRequestDto>> GetPendingAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.AuditLogAccessRequests.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.Status == AuditLogAccessRequestStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AuditLogAccessRequestDto> CreateAsync(CreateAuditLogAccessRequestDto request, CancellationToken cancellationToken = default)
        {
            var entity = new AuditLogAccessRequest
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                RequestedByUserId = request.RequestedByUserId,
                RequestedForRoleName = request.RequestedForRoleName,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                Status = AuditLogAccessRequestStatus.Pending,
                CreatedByUserId = request.RequestedByUserId
            };

            _context.AuditLogAccessRequests.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        public async Task<AuditLogAccessRequestDto> ApproveAsync(ReviewAuditLogAccessRequestDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AuditLogAccessRequests.FirstOrDefaultAsync(x => x.Id == request.RequestId, cancellationToken);
            if (entity == null) throw new NotFoundException("Audit log access request not found.");

            entity.Status = AuditLogAccessRequestStatus.Available;
            entity.FulfilledByUserId = request.ReviewedByUserId;
            entity.FulfilledAt = DateAndTime.NP;
            entity.AvailableFromUtc = DateAndTime.NP;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<AuditLogAccessRequestDto> RejectAsync(ReviewAuditLogAccessRequestDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AuditLogAccessRequests.FirstOrDefaultAsync(x => x.Id == request.RequestId, cancellationToken);
            if (entity == null) throw new NotFoundException("Audit log access request not found.");

            entity.Status = AuditLogAccessRequestStatus.Completed;
            entity.FulfilledByUserId = request.ReviewedByUserId;
            entity.FulfilledAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public Task<bool> ValidateAccessAsync(string requestId, string userId, CancellationToken cancellationToken = default)
        {
            return _context.AuditLogAccessRequests.AsNoTracking()
                .AnyAsync(x => x.Id == requestId && x.RequestedByUserId == userId, cancellationToken);
        }

        //=======================
        private static AuditLogAccessRequestDto MapDto(AuditLogAccessRequest x)
        {
            return new AuditLogAccessRequestDto
            {
                RequestId = x.Id,
                SchoolId = x.SchoolId,
                RequestedByUserId = x.RequestedByUserId,
                RequestedForRoleName = x.RequestedForRoleName,
                FromDate = x.FromDate,
                ToDate = x.ToDate,
                Status = x.Status,
                AvailableFromUtc = x.AvailableFromUtc,
                FulfilledByUserId = x.FulfilledByUserId,
                FulfilledAt = x.FulfilledAt
            };
        }
    }
}
