using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Fees.Models.Dtos;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Enums;

namespace SchoolManagement.Modules.v1.Fees.Services
{
    public class PaymentProofService
    {
        private readonly ApplicationDbContext _context;

        public PaymentProofService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<PaymentProofDto> SubmitAsync(SubmitPaymentProofDto request, CancellationToken cancellationToken = default)
        {
            var entity = new FeePaymentProof
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                StudentId = request.StudentId,
                PayerUserId = request.PayerUserId,
                SchoolPaymentMethodId = request.SchoolPaymentMethodId,
                ScreenshotFileId = request.ScreenshotFileId,
                ClaimedAmount = request.ClaimedAmount,
                Status = PaymentProofStatus.Pending,
                SubmittedAt = DateTime.UtcNow,
                CreatedByUserId = request.PayerUserId
            };

            _context.FeePaymentProofs.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        public async Task<List<PaymentProofDto>> GetByStudentAsync(string studentId, CancellationToken cancellationToken = default)
        {
            return await _context.FeePaymentProofs.AsNoTracking()
                .Where(x => x.StudentId == studentId)
                .OrderByDescending(x => x.SubmittedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<List<PaymentProofDto>> GetPendingForSchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.FeePaymentProofs.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.Status == PaymentProofStatus.Pending)
                .OrderByDescending(x => x.SubmittedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<PaymentProofDto> ApproveAsync(string proofId, string? schoolId, ReviewPaymentProofDto request, string reviewedByUserId, CancellationToken cancellationToken = default)
        {
            if (request.VerifiedAmount <= 0)
                throw new ValidationException("VerifiedAmount must be greater than zero.");

            var entity = await _context.FeePaymentProofs.FirstOrDefaultAsync(x => x.Id == proofId, cancellationToken);
            if (entity == null) throw new NotFoundException("Payment proof not found.");
            if (entity.Status != PaymentProofStatus.Pending)
                throw new ConflictException("Only pending payment proofs can be reviewed.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.VerifiedAmount = request.VerifiedAmount;
            entity.Status = PaymentProofStatus.Verified;
            entity.ReviewedByUserId = reviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.RejectionReason = null;
            entity.UpdatedByUserId = reviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<PaymentProofDto> RejectAsync(string proofId, string? schoolId, ReviewPaymentProofDto request, string reviewedByUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.RejectionReason))
                throw new ValidationException("RejectionReason is required.");

            var entity = await _context.FeePaymentProofs.FirstOrDefaultAsync(x => x.Id == proofId, cancellationToken);
            if (entity == null) throw new NotFoundException("Payment proof not found.");
            if (entity.Status != PaymentProofStatus.Pending)
                throw new ConflictException("Only pending payment proofs can be reviewed.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.Status = PaymentProofStatus.Rejected;
            entity.ReviewedByUserId = reviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.RejectionReason = request.RejectionReason;
            entity.UpdatedByUserId = reviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        private static PaymentProofDto MapDto(FeePaymentProof x)
        {
            return new PaymentProofDto
            {
                FeePaymentProofId = x.Id,
                SchoolId = x.SchoolId,
                StudentId = x.StudentId,
                PayerUserId = x.PayerUserId,
                SchoolPaymentMethodId = x.SchoolPaymentMethodId,
                ScreenshotFileId = x.ScreenshotFileId,
                ClaimedAmount = x.ClaimedAmount,
                VerifiedAmount = x.VerifiedAmount,
                Status = x.Status,
                SubmittedAt = x.SubmittedAt,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAt = x.ReviewedAt,
                RejectionReason = x.RejectionReason
            };
        }
    }
}
