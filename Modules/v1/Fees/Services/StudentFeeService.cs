using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Fees.Models.Dtos;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using SchoolManagement.Modules.v1.Fees.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Fees.Services
{
    public class StudentFeeService
    {
        private readonly ApplicationDbContext _context;

        public StudentFeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<StudentFeeDueDto>> GetStudentDuesAsync(string schoolId, string studentId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.StudentFeeDues.AsNoTracking()
                .Include(x => x.FeeHead)
                .Where(x => x.SchoolId == schoolId && x.StudentId == studentId && x.AcademicYearId == academicYearId)
                .OrderBy(x => x.DueDate)
                .Select(x => MapDueDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<StudentFeeSummaryDto> GetStudentFeeSummaryAsync(string schoolId, string studentId, string academicYearId, CancellationToken cancellationToken = default)
        {
            var dues = await _context.StudentFeeDues.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.StudentId == studentId && x.AcademicYearId == academicYearId)
                .ToListAsync(cancellationToken);

            var totalDue = dues.Sum(x => x.Amount);
            var totalPaid = dues.Sum(x => x.PaidAmount);

            return new StudentFeeSummaryDto
            {
                TotalDueAmount = totalDue,
                TotalPaidAmount = totalPaid,
                TotalOutstandingAmount = totalDue - totalPaid,
                UnpaidCount = dues.Count(x => x.Status == FeeDueStatus.Unpaid),
                PartiallyPaidCount = dues.Count(x => x.Status == FeeDueStatus.PartiallyPaid),
                PaidCount = dues.Count(x => x.Status == FeeDueStatus.Paid)
            };
        }

        //=======================
        public async Task<int> GenerateDuesFromClassStructureAsync(string schoolId, string academicYearId, string classId, string actorUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(schoolId)) throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(academicYearId)) throw new ValidationException("AcademicYearId is required.");
            if (string.IsNullOrWhiteSpace(classId)) throw new ValidationException("ClassId is required.");

            var structure = await _context.ClassFeeStructures.AsNoTracking()
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.AcademicClassId == classId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (structure == null) throw new NotFoundException("Active class fee structure not found.");

            var enrollments = await _context.Enrollment.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.AcademicClassId == classId && x.Status == EnrollmentStatus.Active)
                .ToListAsync(cancellationToken);

            var created = 0;

            foreach (var enrollment in enrollments)
            {
                foreach (var item in structure.Items.Where(i => i.IsActive && !i.IsDeleted))
                {
                    var exists = await _context.StudentFeeDues.AsNoTracking().AnyAsync(x =>
                        x.SchoolId == schoolId &&
                        x.StudentId == enrollment.StudentId &&
                        x.EnrollmentId == enrollment.Id &&
                        x.AcademicYearId == academicYearId &&
                        x.FeeHeadId == item.FeeHeadId &&
                        x.DueType == FeeDueType.OneTime,
                        cancellationToken);

                    if (exists) continue;

                    _context.StudentFeeDues.Add(new StudentFeeDue
                    {
                        Id = Guid.NewGuid().ToString(),
                        SchoolId = schoolId,
                        StudentId = enrollment.StudentId,
                        EnrollmentId = enrollment.Id,
                        AcademicYearId = academicYearId,
                        FeeHeadId = item.FeeHeadId,
                        DueType = FeeDueType.OneTime,
                        DueDate = DateOnly.FromDateTime(DateAndTime.NP).AddDays(item.GraceDays),
                        Amount = item.Amount,
                        PaidAmount = 0m,
                        Status = FeeDueStatus.Unpaid,
                        IsSystemGenerated = true,
                        CreatedByUserId = actorUserId
                    });

                    created++;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return created;
        }

        //=======================
        public async Task<int> AllocateApprovedPaymentProofAsync(string feePaymentProofId, string? schoolId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var proof = await _context.FeePaymentProofs
                .FirstOrDefaultAsync(x => x.Id == feePaymentProofId, cancellationToken);
            if (proof == null) throw new NotFoundException("Payment proof not found.");
            if (proof.Status != PaymentProofStatus.Verified) throw new ConflictException("Only verified payment proof can be allocated.");
            if (!string.IsNullOrWhiteSpace(schoolId) && proof.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            var amountToAllocate = proof.VerifiedAmount ?? 0m;
            if (amountToAllocate <= 0m) return 0;

            var dues = await _context.StudentFeeDues
                .Where(x => x.StudentId == proof.StudentId && x.SchoolId == proof.SchoolId && x.Status != FeeDueStatus.Paid)
                .OrderBy(x => x.DueDate)
                .ToListAsync(cancellationToken);

            var allocationCount = 0;

            foreach (var due in dues)
            {
                if (amountToAllocate <= 0m) break;

                var remaining = due.Amount - due.PaidAmount;
                if (remaining <= 0m) continue;

                var allocate = Math.Min(remaining, amountToAllocate);

                _context.FeePaymentAllocations.Add(new FeePaymentAllocation
                {
                    Id = Guid.NewGuid().ToString(),
                    FeePaymentProofId = proof.Id,
                    StudentFeeDueId = due.Id,
                    AmountAllocated = allocate,
                    CreatedByUserId = actorUserId
                });

                due.PaidAmount += allocate;
                due.Status = due.PaidAmount >= due.Amount ? FeeDueStatus.Paid : FeeDueStatus.PartiallyPaid;
                due.UpdatedByUserId = actorUserId;
                due.UpdatedAt = DateAndTime.NP;

                amountToAllocate -= allocate;
                allocationCount++;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return allocationCount;
        }

        //=======================
        private static StudentFeeDueDto MapDueDto(StudentFeeDue x)
        {
            return new StudentFeeDueDto
            {
                StudentFeeDueId = x.Id,
                SchoolId = x.SchoolId,
                StudentId = x.StudentId,
                EnrollmentId = x.EnrollmentId,
                AcademicYearId = x.AcademicYearId,
                FeeHeadId = x.FeeHeadId,
                FeeHeadName = x.FeeHead != null ? x.FeeHead.Name : string.Empty,
                Currency = x.FeeHead != null ? x.FeeHead.Currency : string.Empty,
                DueType = x.DueType,
                DueYear = x.DueYear,
                DueMonth = x.DueMonth,
                DueDate = x.DueDate,
                Amount = x.Amount,
                PaidAmount = x.PaidAmount,
                Status = x.Status,
                IsSystemGenerated = x.IsSystemGenerated,
                Remarks = x.Remarks
            };
        }
    }
}
