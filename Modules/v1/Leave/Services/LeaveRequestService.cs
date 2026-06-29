using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Leave.Models.Dtos;
using SchoolManagement.Modules.v1.Leave.Models.Entities;
using SchoolManagement.Modules.v1.Leave.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Leave.Services
{
    public class LeaveRequestService
    {
        private readonly ApplicationDbContext _context;

        public LeaveRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<LeaveRequestDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.LeaveRequests.AsNoTracking()
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<LeaveRequestDto>> GetByRequesterAsync(string requestedByUserId, CancellationToken cancellationToken = default)
        {
            return await _context.LeaveRequests.AsNoTracking()
                .Where(x => x.RequestedByUserId == requestedByUserId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<LeaveRequestDto>> GetPendingBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.LeaveRequests.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.Status == LeaveRequestStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<LeaveRequestDto> GetByIdAsync(string leaveRequestId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.LeaveRequests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == leaveRequestId, cancellationToken);
            if (entity == null) throw new NotFoundException("Leave request not found.");

            return MapDto(entity);
        }

        public async Task<LeaveRequestDto> CreateAsync(CreateLeaveRequestDto request, CancellationToken cancellationToken = default)
        {
            ValidateCreateRequest(request);
            await ValidateApplicantReferences(request, cancellationToken);

            var entity = new LeaveRequest
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                RequestedByUserId = request.RequestedByUserId,
                ApplicantRoleType = request.ApplicantRoleType,
                StudentId = request.StudentId,
                TeacherId = request.TeacherId,
                FromDate = request.FromDate,
                NumberOfDays = request.NumberOfDays,
                TeacherLeaveReasonType = request.TeacherLeaveReasonType,
                ReasonText = request.ReasonText?.Trim(),
                AttachmentFileId = request.AttachmentFileId,
                Status = LeaveRequestStatus.Pending,
                CreatedByUserId = request.RequestedByUserId
            };

            _context.LeaveRequests.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<LeaveRequestDto> ApproveAsync(string leaveRequestId, ReviewLeaveRequestDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.LeaveRequests.FirstOrDefaultAsync(x => x.Id == leaveRequestId, cancellationToken);
            if (entity == null) throw new NotFoundException("Leave request not found.");
            if (entity.Status != LeaveRequestStatus.Pending) throw new ConflictException("Only pending leave requests can be reviewed.");

            entity.Status = LeaveRequestStatus.Approved;
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.RejectionReason = null;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        public async Task<LeaveRequestDto> RejectAsync(string leaveRequestId, ReviewLeaveRequestDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.LeaveRequests.FirstOrDefaultAsync(x => x.Id == leaveRequestId, cancellationToken);
            if (entity == null) throw new NotFoundException("Leave request not found.");
            if (entity.Status != LeaveRequestStatus.Pending) throw new ConflictException("Only pending leave requests can be reviewed.");
            if (string.IsNullOrWhiteSpace(request.RejectionReason)) throw new ValidationException("Rejection reason is required.");

            entity.Status = LeaveRequestStatus.Rejected;
            entity.RejectionReason = request.RejectionReason.Trim();
            entity.ReviewedByUserId = request.ReviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.ReviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        public Task<bool> ValidateLeaveRequestOwnershipAsync(string schoolId, string leaveRequestId, CancellationToken cancellationToken = default)
        {
            return _context.LeaveRequests.AsNoTracking()
                .AnyAsync(x => x.Id == leaveRequestId && x.SchoolId == schoolId, cancellationToken);
        }

        private async Task ValidateApplicantReferences(CreateLeaveRequestDto request, CancellationToken cancellationToken)
        {
            if (request.ApplicantRoleType == LeaveApplicantRoleType.Student)
            {
                if (string.IsNullOrWhiteSpace(request.StudentId))
                    throw new ValidationException("StudentId is required for student leave request.");

                var studentExists = await _context.Students.AsNoTracking()
                    .AnyAsync(x => x.Id == request.StudentId && x.SchoolId == request.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);

                if (!studentExists) throw new NotFoundException("Student not found.");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(request.TeacherId))
                    throw new ValidationException("TeacherId is required for teacher/headteacher leave request.");

                var teacherExists = await _context.Teachers.AsNoTracking()
                    .AnyAsync(x => x.Id == request.TeacherId && x.SchoolId == request.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);

                if (!teacherExists) throw new NotFoundException("Teacher not found.");
            }
        }

        private static LeaveRequestDto MapDto(LeaveRequest x)
        {
            return new LeaveRequestDto
            {
                LeaveRequestId = x.Id,
                SchoolId = x.SchoolId,
                RequestedByUserId = x.RequestedByUserId,
                ApplicantRoleType = x.ApplicantRoleType,
                StudentId = x.StudentId,
                TeacherId = x.TeacherId,
                FromDate = x.FromDate,
                NumberOfDays = x.NumberOfDays,
                TeacherLeaveReasonType = x.TeacherLeaveReasonType,
                ReasonText = x.ReasonText,
                AttachmentFileId = x.AttachmentFileId,
                Status = x.Status,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAt = x.ReviewedAt,
                RejectionReason = x.RejectionReason
            };
        }

        private void ValidateCreateRequest(CreateLeaveRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.RequestedByUserId)) throw new ValidationException("RequestedByUserId is required.");
            if (request.NumberOfDays <= 0) throw new ValidationException("NumberOfDays must be greater than zero.");
            if (request.ApplicantRoleType != LeaveApplicantRoleType.Student && request.TeacherLeaveReasonType == null)
                throw new ValidationException("TeacherLeaveReasonType is required for teacher/headteacher leave request.");
        }
    }
}
