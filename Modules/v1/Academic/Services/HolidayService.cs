using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Academic.Services
{
    public class HolidayService
    {
        private readonly ApplicationDbContext _context;

        public HolidayService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<HolidayDto>> GetBySchoolAsync(string schoolId, string? academicYearId = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Holidays.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.IsActive);

            if (!string.IsNullOrWhiteSpace(academicYearId))
                query = query.Where(x => x.AcademicYearId == academicYearId);

            if (fromDate.HasValue)
                query = query.Where(x => x.EndDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(x => x.StartDate <= toDate.Value);

            return await query
                .OrderBy(x => x.StartDate)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<HolidayDto> GetByIdAsync(string holidayId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Holidays.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == holidayId && x.IsActive, cancellationToken);
            if (entity == null) throw new NotFoundException("Holiday not found.");

            return MapDto(entity);
        }

        //=======================
        public async Task<HolidayDto> CreateAsync(HolidayUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateRequest(request);

            var yearExists = await _context.AcademicYears.AsNoTracking()
                .AnyAsync(x => x.Id == request.AcademicYearId && x.SchoolId == request.SchoolId && !x.IsDeleted, cancellationToken);
            if (!yearExists) throw new NotFoundException("Academic year not found for this school.");

            var entity = new Holiday
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                Title = request.Title.Trim(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Description = request.Description?.Trim(),
                IsActive = true,
                CreatedByUserId = actorUserId
            };

            _context.Holidays.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        public async Task<HolidayDto> UpdateAsync(string holidayId, HolidayUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateRequest(request);

            var entity = await _context.Holidays.FirstOrDefaultAsync(x => x.Id == holidayId && x.IsActive, cancellationToken);
            if (entity == null) throw new NotFoundException("Holiday not found.");

            entity.Title = request.Title.Trim();
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
            entity.Description = request.Description?.Trim();
            entity.IsActive = request.IsActive;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        public async Task DeleteAsync(string holidayId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Holidays.FirstOrDefaultAsync(x => x.Id == holidayId && x.IsActive, cancellationToken);
            if (entity == null) throw new NotFoundException("Holiday not found.");

            entity.IsActive = false;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<HolidayIsHolidayResultDto> IsHolidayAsync(string schoolId, DateOnly date, CancellationToken cancellationToken = default)
        {
            var holiday = await _context.Holidays.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.IsActive && x.StartDate <= date && x.EndDate >= date)
                .Select(x => new HolidayIsHolidayResultDto
                {
                    IsHoliday = true,
                    Title = x.Title,
                    Description = x.Description
                })
                .FirstOrDefaultAsync(cancellationToken);

            return holiday ?? new HolidayIsHolidayResultDto { IsHoliday = false };
        }

        //=======================
        public Task<bool> ValidateHolidayOwnershipAsync(string schoolId, string holidayId, CancellationToken cancellationToken = default)
        {
            return _context.Holidays.AsNoTracking()
                .AnyAsync(x => x.Id == holidayId && x.SchoolId == schoolId && x.IsActive, cancellationToken);
        }

        //=======================
        private static HolidayDto MapDto(Holiday x)
        {
            return new HolidayDto
            {
                Id = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                Title = x.Title,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Description = x.Description,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            };
        }

        //=======================
        private static void ValidateRequest(HolidayUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Title)) throw new ValidationException("Holiday title is required.");
            if (request.StartDate > request.EndDate) throw new ValidationException("Start date cannot be after end date.");
        }
    }
}
