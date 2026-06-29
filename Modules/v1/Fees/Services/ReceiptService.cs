using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Fees.Models.Dtos;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Enums;

namespace SchoolManagement.Modules.v1.Fees.Services
{
    public class ReceiptService
    {
        private readonly ApplicationDbContext _context;

        public ReceiptService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<ReceiptDto> GenerateAsync(GenerateReceiptDto request, CancellationToken cancellationToken = default)
        {
            ValidateGenerateRequest(request);

            var receipt = new FeeReceipt
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                StudentId = request.StudentId,
                FeePaymentProofId = request.FeePaymentProofId,
                ReceiptNumber = $"RCP-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}",
                TotalAmount = request.TotalAmount,
                Status = ReceiptStatus.Active,
                GeneratedByUserId = request.GeneratedByUserId,
                GeneratedAt = DateAndTime.NP,
                StudentDownloadOpen = request.StudentDownloadOpen,
                GuardianDownloadOpen = request.GuardianDownloadOpen,
                CreatedByUserId = request.GeneratedByUserId
            };

            _context.FeeReceipts.Add(receipt);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(receipt);
        }

        //=======================
        public async Task<ReceiptDto> GetByIdAsync(string receiptId, string? schoolId, CancellationToken cancellationToken = default)
        {
            var receipt = await _context.FeeReceipts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == receiptId, cancellationToken);
            if (receipt == null) throw new NotFoundException("Receipt not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && receipt.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            return MapDto(receipt);
        }

        //=======================
        public async Task<List<ReceiptDto>> GetByStudentAsync(string schoolId, string studentId, CancellationToken cancellationToken = default)
        {
            return await _context.FeeReceipts.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.StudentId == studentId)
                .OrderByDescending(x => x.GeneratedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<ReceiptDto> ReverseAsync(string receiptId, string? schoolId, ReverseReceiptDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new ValidationException("Reason is required for reversal.");

            var receipt = await _context.FeeReceipts.FirstOrDefaultAsync(x => x.Id == receiptId, cancellationToken);
            if (receipt == null) throw new NotFoundException("Receipt not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && receipt.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");
            if (receipt.Status != ReceiptStatus.Active)
                throw new ConflictException("Only active receipts can be reversed.");

            receipt.Status = ReceiptStatus.Reversed;
            receipt.UpdatedByUserId = request.ReversedByUserId;
            receipt.UpdatedAt = DateAndTime.NP;

            _context.FeeReceiptReversals.Add(new FeeReceiptReversal
            {
                Id = Guid.NewGuid().ToString(),
                FeeReceiptId = receiptId,
                ReversedByUserId = request.ReversedByUserId,
                ReversedAt = DateAndTime.NP,
                Reason = request.Reason,
                CreatedByUserId = request.ReversedByUserId
            });

            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(receipt);
        }

        //=======================
        private static void ValidateGenerateRequest(GenerateReceiptDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId))
                throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.StudentId))
                throw new ValidationException("StudentId is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicYearId))
                throw new ValidationException("AcademicYearId is required.");
            if (string.IsNullOrWhiteSpace(request.FeePaymentProofId))
                throw new ValidationException("FeePaymentProofId is required.");
            if (request.TotalAmount <= 0)
                throw new ValidationException("TotalAmount must be greater than zero.");
        }

        //=======================
        private static ReceiptDto MapDto(FeeReceipt x)
        {
            return new ReceiptDto
            {
                FeeReceiptId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                StudentId = x.StudentId,
                FeePaymentProofId = x.FeePaymentProofId,
                ReceiptNumber = x.ReceiptNumber,
                TotalAmount = x.TotalAmount,
                Status = x.Status,
                GeneratedByUserId = x.GeneratedByUserId,
                GeneratedAt = x.GeneratedAt,
                StudentDownloadOpen = x.StudentDownloadOpen,
                GuardianDownloadOpen = x.GuardianDownloadOpen
            };
        }
    }
}
