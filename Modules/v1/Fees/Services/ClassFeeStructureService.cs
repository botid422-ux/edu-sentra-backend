using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Fees.Models.Dtos;
using SchoolManagement.Modules.v1.Fees.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Fees.Services
{
    public class ClassFeeStructureService
    {
        private readonly ApplicationDbContext _context;

        public ClassFeeStructureService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<ClassFeeStructureDto?> GetByClassAsync(string schoolId, string academicYearId, string classId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ClassFeeStructures.AsNoTracking()
                .Include(x => x.Items).ThenInclude(i => i.FeeHead)
                .FirstOrDefaultAsync(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.AcademicClassId == classId && !x.IsDeleted, cancellationToken);

            return entity == null ? null : MapDto(entity);
        }

        //=======================
        public async Task<ClassFeeStructureDto> UpsertAsync(ClassFeeStructureUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = await _context.ClassFeeStructures
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.AcademicClassId == request.AcademicClassId && !x.IsDeleted, cancellationToken);

            if (entity == null)
            {
                entity = new ClassFeeStructure
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = request.SchoolId,
                    AcademicYearId = request.AcademicYearId,
                    AcademicClassId = request.AcademicClassId,
                    IsActive = request.IsActive,
                    IsDeleted = false,
                    CreatedByUserId = actorUserId
                };
                _context.ClassFeeStructures.Add(entity);
            }
            else
            {
                entity.IsActive = request.IsActive;
                entity.UpdatedByUserId = actorUserId;
                entity.UpdatedAt = DateAndTime.NP;
            }

            var existingItems = entity.Items.ToList();
            if (existingItems.Count > 0)
            {
                _context.ClassFeeStructureItems.RemoveRange(existingItems);
            }

            foreach (var item in request.Items)
            {
                _context.ClassFeeStructureItems.Add(new ClassFeeStructureItem
                {
                    Id = Guid.NewGuid().ToString(),
                    ClassFeeStructureId = entity.Id,
                    FeeHeadId = item.FeeHeadId,
                    Amount = item.Amount,
                    GraceDays = item.GraceDays,
                    IsActive = item.IsActive,
                    IsDeleted = false,
                    CreatedByUserId = actorUserId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            var saved = await _context.ClassFeeStructures.AsNoTracking()
                .Include(x => x.Items).ThenInclude(i => i.FeeHead)
                .FirstAsync(x => x.Id == entity.Id, cancellationToken);
            return MapDto(saved);
        }

        //=======================
        public async Task DeleteAsync(string classFeeStructureId, string? schoolId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ClassFeeStructures.FirstOrDefaultAsync(x => x.Id == classFeeStructureId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Class fee structure not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.DeletedByUserId = actorUserId;
            entity.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        private static void ValidateUpsertRequest(ClassFeeStructureUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId))
                throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicYearId))
                throw new ValidationException("AcademicYearId is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicClassId))
                throw new ValidationException("AcademicClassId is required.");
            if (request.Items == null || request.Items.Count == 0)
                throw new ValidationException("At least one fee item is required.");
            foreach (var item in request.Items)
            {
                if (string.IsNullOrWhiteSpace(item.FeeHeadId))
                    throw new ValidationException("FeeHeadId is required for each item.");
                if (item.Amount <= 0)
                    throw new ValidationException("Amount must be greater than zero for each item.");
            }
        }

        //=======================
        private static ClassFeeStructureDto MapDto(ClassFeeStructure x)
        {
            return new ClassFeeStructureDto
            {
                ClassFeeStructureId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                AcademicClassId = x.AcademicClassId,
                IsActive = x.IsActive,
                Items = x.Items.Where(i => !i.IsDeleted).Select(i => new ClassFeeStructureItemDto
                {
                    ClassFeeStructureItemId = i.Id,
                    FeeHeadId = i.FeeHeadId,
                    FeeHeadName = i.FeeHead != null ? i.FeeHead.Name : string.Empty,
                    Amount = i.Amount,
                    GraceDays = i.GraceDays,
                    Currency = i.FeeHead != null ? i.FeeHead.Currency : string.Empty,
                    IsActive = i.IsActive
                }).ToList()
            };
        }
    }
}
