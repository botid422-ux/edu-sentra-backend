using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Fees.Models.Dtos;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Fees.Services
{
    public class FeeHeadService
    {
        private readonly ApplicationDbContext _context;

        public FeeHeadService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<FeeHeadDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.FeeHeads.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderBy(x => x.Name)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<FeeHeadDto> GetByIdAsync(string feeHeadId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.FeeHeads.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == feeHeadId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Fee head not found.");
            return MapDto(entity);
        }

        //=======================
        public async Task<FeeHeadDto> CreateAsync(FeeHeadUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = new FeeHead
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                Name = request.Name.Trim(),
                FrequencyType = request.FrequencyType,
                Currency = request.Currency?.Trim().ToUpperInvariant() ?? "USD",
                IsActive = request.IsActive,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.FeeHeads.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        public async Task<FeeHeadDto> UpdateAsync(string feeHeadId, string? schoolId, FeeHeadUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = await _context.FeeHeads.FirstOrDefaultAsync(x => x.Id == feeHeadId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Fee head not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.Name = request.Name.Trim();
            entity.FrequencyType = request.FrequencyType;
            entity.Currency = request.Currency?.Trim().ToUpperInvariant() ?? "USD";
            entity.IsActive = request.IsActive;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        public async Task DeleteAsync(string feeHeadId, string? schoolId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.FeeHeads.FirstOrDefaultAsync(x => x.Id == feeHeadId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Fee head not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.IsDeleted = true;
            entity.DeletedByUserId = actorUserId;
            entity.DeletedAt = DateAndTime.NP;
            entity.IsActive = false;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        private static void ValidateUpsertRequest(FeeHeadUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId))
                throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ValidationException("Name is required.");
            if (string.IsNullOrWhiteSpace(request.Currency))
                throw new ValidationException("Currency is required.");
        }

        //=======================
        private static FeeHeadDto MapDto(FeeHead x)
        {
            return new FeeHeadDto
            {
                FeeHeadId = x.Id,
                SchoolId = x.SchoolId,
                Name = x.Name,
                FrequencyType = x.FrequencyType,
                Currency = x.Currency,
                IsActive = x.IsActive
            };
        }
    }
}
