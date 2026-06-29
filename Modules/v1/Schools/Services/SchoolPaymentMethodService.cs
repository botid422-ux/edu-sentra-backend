using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Entities;

namespace SchoolManagement.Modules.v1.Schools.Services
{
    public class SchoolPaymentMethodService
    {
        private readonly ApplicationDbContext _context;

        public SchoolPaymentMethodService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SchoolPaymentMethodDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.SchoolPaymentMethods.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.IsActive)
                .ThenBy(x => x.Name)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<SchoolPaymentMethodDto> GetByIdAsync(string paymentMethodId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.SchoolPaymentMethods.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == paymentMethodId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("School payment method not found.");
            return MapDto(entity);
        }

        public async Task<SchoolPaymentMethodDto> CreateAsync(string schoolId, CreateSchoolPaymentMethodRequestDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = new SchoolPaymentMethod
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                Name = request.Name.Trim(),
                MethodType = request.MethodType,
                AccountName = request.AccountName?.Trim(),
                AccountNumber = request.AccountNumber?.Trim(),
                Instructions = request.Instructions?.Trim(),
                QrFileId = request.QrFileId,
                IsActive = true,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.SchoolPaymentMethods.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<SchoolPaymentMethodDto> UpdateAsync(string paymentMethodId, string? schoolId, UpdateSchoolPaymentMethodRequestDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.SchoolPaymentMethods.FirstOrDefaultAsync(x => x.Id == paymentMethodId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("School payment method not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.Name = request.Name.Trim();
            entity.MethodType = request.MethodType;
            entity.AccountName = request.AccountName?.Trim();
            entity.AccountNumber = request.AccountNumber?.Trim();
            entity.Instructions = request.Instructions?.Trim();
            entity.QrFileId = request.QrFileId;
            entity.IsActive = request.IsActive;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task DeleteAsync(string paymentMethodId, string? schoolId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.SchoolPaymentMethods.FirstOrDefaultAsync(x => x.Id == paymentMethodId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("School payment method not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.DeletedByUserId = actorUserId;
            entity.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> ValidateOwnershipAsync(string schoolId, string paymentMethodId, CancellationToken cancellationToken = default)
        {
            return _context.SchoolPaymentMethods.AsNoTracking()
                .AnyAsync(x => x.Id == paymentMethodId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }

        private static SchoolPaymentMethodDto MapDto(SchoolPaymentMethod x)
        {
            return new SchoolPaymentMethodDto
            {
                PaymentMethodId = x.Id,
                Name = x.Name,
                MethodType = x.MethodType,
                AccountName = x.AccountName,
                AccountNumber = x.AccountNumber,
                Instructions = x.Instructions,
                QrFileId = x.QrFileId,
                IsActive = x.IsActive
            };
        }
    }
}
