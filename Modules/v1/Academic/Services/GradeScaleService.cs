using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace SchoolManagement.Modules.v1.Academic.Services
{
    public class GradeScaleService
    {
        private readonly ApplicationDbContext _context;

        public GradeScaleService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<object>> GetAllAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.GradeScaleVersions.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId)
                .OrderByDescending(x => x.IsActive)
                .ThenBy(x => x.Name)
                .Select(x => (object)new
                {
                    x.Id,
                    x.SchoolId,
                    x.AcademicYearId,
                    x.Name,
                    x.IsActive,
                    x.IsLocked,
                    x.LockedByUserId,
                    x.LockedAt
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<object> GetByIdAsync(string gradeScaleId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GradeScaleVersions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == gradeScaleId, cancellationToken);
            if (entity == null) throw new NotFoundException("Grade scale not found.");

            return new
            {
                entity.Id,
                entity.SchoolId,
                entity.AcademicYearId,
                entity.Name,
                entity.IsActive,
                entity.IsLocked,
                entity.LockedByUserId,
                entity.LockedAt
            };
        }

        //=======================
        public async Task<object> CreateAsync(string schoolId, string academicYearId, object requestDto, CancellationToken cancellationToken = default)
        {
            var yearExists = await _context.AcademicYears.AsNoTracking()
                .AnyAsync(x => x.Id == academicYearId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
            if (!yearExists) throw new NotFoundException("Academic year not found.");

            var request = ConvertDto<GradeScaleUpsertDto>(requestDto);
            ValidateRequest(request);

            var entity = new GradeScaleVersion
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                AcademicYearId = academicYearId,
                Name = request.Name.Trim(),
                IsActive = request.IsActive,
                IsLocked = false
            };

            _context.GradeScaleVersions.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> UpdateAsync(string gradeScaleId, object requestDto, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GradeScaleVersions.FirstOrDefaultAsync(x => x.Id == gradeScaleId, cancellationToken);
            if (entity == null) throw new NotFoundException("Grade scale not found.");
            if (entity.IsLocked) throw new ConflictException("Locked grade scale cannot be updated.");

            var request = ConvertDto<GradeScaleUpsertDto>(requestDto);
            ValidateRequest(request);

            entity.Name = request.Name.Trim();
            entity.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> ActivateAsync(string gradeScaleId, string activatedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GradeScaleVersions.FirstOrDefaultAsync(x => x.Id == gradeScaleId, cancellationToken);
            if (entity == null) throw new NotFoundException("Grade scale not found.");

            var others = await _context.GradeScaleVersions
                .Where(x => x.SchoolId == entity.SchoolId && x.AcademicYearId == entity.AcademicYearId && x.Id != entity.Id && x.IsActive)
                .ToListAsync(cancellationToken);

            foreach (var item in others)
            {
                item.IsActive = false;
                item.UpdatedByUserId = activatedByUserId;
                item.UpdatedAt = DateAndTime.NP;
            }

            entity.IsActive = true;
            entity.UpdatedByUserId = activatedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> LockAsync(string gradeScaleId, string lockedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GradeScaleVersions.FirstOrDefaultAsync(x => x.Id == gradeScaleId, cancellationToken);
            if (entity == null) throw new NotFoundException("Grade scale not found.");

            entity.IsLocked = true;
            entity.LockedByUserId = lockedByUserId;
            entity.LockedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object?> GetActiveGradeScaleAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GradeScaleVersions.AsNoTracking()
                .FirstOrDefaultAsync(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.IsActive, cancellationToken);

            if (entity == null) return null;

            return new
            {
                entity.Id,
                entity.SchoolId,
                entity.AcademicYearId,
                entity.Name,
                entity.IsActive,
                entity.IsLocked,
                entity.LockedByUserId,
                entity.LockedAt
            };
        }

        //=======================
        public Task<bool> ValidateGradeScaleOwnershipAsync(string schoolId, string gradeScaleId, CancellationToken cancellationToken = default)
        {
            return _context.GradeScaleVersions.AsNoTracking()
                .AnyAsync(x => x.Id == gradeScaleId && x.SchoolId == schoolId, cancellationToken);
        }

        //=======================
        private static T ConvertDto<T>(object requestDto)
        {
            if (requestDto is T typed) return typed;

            if (requestDto is JsonElement json)
            {
                var model = json.Deserialize<T>();
                if (model != null) return model;
            }

            throw new ValidationException("Invalid request payload.");
        }

        //=======================
        private static void ValidateRequest(GradeScaleUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new ValidationException("Grade scale name is required.");
        }
    }
}
