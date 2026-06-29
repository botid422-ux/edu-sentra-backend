using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace SchoolManagement.Modules.v1.Academic.Services
{
    public class ClassService
    {
        private readonly ApplicationDbContext _context;

        public ClassService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<object>> GetByAcademicYearAsync(string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.AcademicClasses.AsNoTracking()
                .Where(x => x.AcademicYearId == academicYearId)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .Select(x => (object)new
                {
                    x.Id,
                    x.SchoolId,
                    x.AcademicYearId,
                    x.Name,
                    x.SortOrder,
                    x.TotalPeriodsPerWeek,
                    x.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<object> GetByIdAsync(string classId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicClasses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
            if (entity == null) throw new NotFoundException("Class not found.");

            return new
            {
                entity.Id,
                entity.SchoolId,
                entity.AcademicYearId,
                entity.Name,
                entity.SortOrder,
                entity.TotalPeriodsPerWeek,
                entity.IsActive
            };
        }

        //=======================
        public async Task<object> CreateAsync(string schoolId, string academicYearId, object requestDto, CancellationToken cancellationToken = default)
        {
            var yearExists = await _context.AcademicYears.AsNoTracking().AnyAsync(x => x.Id == academicYearId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
            if (!yearExists) throw new NotFoundException("Academic year not found.");

            var request = ConvertDto<AcademicClassUpsertDto>(requestDto);
            ValidateRequest(request);

            var entity = new AcademicClass
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                AcademicYearId = academicYearId,
                Name = request.Name,
                SortOrder = AcademicLevel.Levels[request.Name],
                TotalPeriodsPerWeek = request.TotalPeriodsPerWeek,
                IsActive = request.IsActive
            };

            _context.AcademicClasses.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> UpdateAsync(string classId, object requestDto, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicClasses.FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
            if (entity == null) throw new NotFoundException("Class not found.");

            var request = ConvertDto<AcademicClassUpsertDto>(requestDto);
            ValidateRequest(request);

            entity.Name = request.Name;
            entity.SortOrder = AcademicLevel.Levels[request.Name];
            entity.TotalPeriodsPerWeek = request.TotalPeriodsPerWeek;
            entity.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task DeleteAsync(string classId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicClasses.FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
            if (entity == null) throw new NotFoundException("Class not found.");

            entity.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<List<object>> GetClassLookupAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.AcademicClasses.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.IsActive)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Name)
                .Select(x => (object)new LookupDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public Task<bool> ValidateClassOwnershipAsync(string schoolId, string classId, CancellationToken cancellationToken = default)
        {
            return _context.AcademicClasses.AsNoTracking().AnyAsync(x => x.Id == classId && x.SchoolId == schoolId, cancellationToken);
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
        private static void ValidateRequest(AcademicClassUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new ValidationException("Class name is required.");
            if (request.TotalPeriodsPerWeek < 0) throw new ValidationException("Total periods per week cannot be negative.");
        }
    }
}
