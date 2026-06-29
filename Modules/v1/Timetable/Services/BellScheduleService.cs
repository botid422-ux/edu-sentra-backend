using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Services;
using SchoolManagement.Modules.v1.Timetable.Models.Dtos;
using SchoolManagement.Modules.v1.Timetable.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Timetable.Services
{
    public class BellScheduleService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AuthService _authService;

        public BellScheduleService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, AuthService authService)
        {
            _context = context;
            _userManager = userManager;
            _authService = authService; 
        }

        //=======================
        public async Task<List<BellScheduleDayDto>> GetDaySchedulesAsync(ApplicationUser user, string academicYearId, CancellationToken cancellationToken = default)
        {

            if (!user.IsSuperAdmin)
            {              
                var schoolIds = await _authService.GetUserSchoolIdsAsync(user.Id, cancellationToken);               
                var days = await _context.BellScheduleDays.AsNoTracking()
                    .Where(x => x.AcademicYearId == academicYearId && !x.IsDeleted && x.SchoolId==schoolIds.First())
                    .Include(x => x.BellScheduleSlots.Where(s => !s.IsDeleted))
                    .OrderBy(x => x.Weekday)
                    .ToListAsync(cancellationToken);
                return days.Select(MapDay).ToList();    
            }
            else
            {
                var days = await _context.BellScheduleDays.AsNoTracking()
                    .Where(x => x.AcademicYearId == academicYearId && !x.IsDeleted)
                    .Include(x => x.BellScheduleSlots.Where(s => !s.IsDeleted))
                    .OrderBy(x => x.Weekday)
                    .ToListAsync(cancellationToken);
                return days.Select(MapDay).ToList();
            }
        }

        //=======================
        public async Task<BellScheduleDayDto> GetDayScheduleByIdAsync(string bellScheduleDayId, CancellationToken cancellationToken = default)
        {
            var day = await _context.BellScheduleDays.AsNoTracking()
                .Include(x => x.BellScheduleSlots.Where(s => !s.IsDeleted))
                .FirstOrDefaultAsync(x => x.Id == bellScheduleDayId && !x.IsDeleted, cancellationToken);

            if (day == null) throw new NotFoundException("Bell schedule day not found.");
            return MapDay(day);
        }

        //=======================
        public async Task<BellScheduleDayDto> UpsertDayScheduleAsync(BellScheduleDayUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var day = await _context.BellScheduleDays
                .FirstOrDefaultAsync(x => x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.Weekday == request.Weekday && !x.IsDeleted, cancellationToken);


            if (day == null)
            {
                day = new BellScheduleDay
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = request.SchoolId,
                    AcademicYearId = request.AcademicYearId,
                    Weekday = request.Weekday,
                    IsWorkingDay = request.IsWorkingDay,
                    IsDeleted = false,
                    CreatedByUserId = actorUserId
                };
                _context.BellScheduleDays.Add(day);
            }
            else
            {
                day.IsWorkingDay = request.IsWorkingDay;
                day.UpdatedByUserId = actorUserId;
                day.UpdatedAt = DateAndTime.NP;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetDayScheduleByIdAsync(day.Id, cancellationToken);
        }

        //=======================
        public async Task DeleteDayScheduleAsync(string bellScheduleDayId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var day = await _context.BellScheduleDays.FirstOrDefaultAsync(x => x.Id == bellScheduleDayId && !x.IsDeleted, cancellationToken);
            if (day == null) throw new NotFoundException("Bell schedule day not found.");

            day.IsDeleted = true;
            day.DeletedAt = DateAndTime.NP;
            day.DeletedByUserId = actorUserId;

            var slots = await _context.BellScheduleSlots.Where(x => x.BellScheduleDayId == bellScheduleDayId && !x.IsDeleted).ToListAsync(cancellationToken);
            foreach (var slot in slots)
            {
                slot.IsDeleted = true;
                slot.DeletedAt = DateAndTime.NP;
                slot.DeletedByUserId = actorUserId;
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<BellScheduleSlotDto> AddSlotAsync(BellScheduleSlotUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateSlot(request);

            var day = await _context.BellScheduleDays.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.BellScheduleDayId && !x.IsDeleted, cancellationToken);
            if (day == null) throw new NotFoundException("Bell schedule day not found.");
            if(!day.IsWorkingDay) throw new ValidationException("Cannot add a slot to a non-working day.");

            var existingSlots = await _context.BellScheduleSlots.AsNoTracking()
                                .Where(x => x.BellScheduleDayId == request.BellScheduleDayId &&
                                            !x.IsDeleted &&
                                            (x.SlotOrder == request.SlotOrder || 
                                            (x.TeachingPeriodNumber==request.TeachingPeriodNumber && x.TeachingPeriodNumber!=null)))
                                .ToListAsync(cancellationToken);
           if(existingSlots.Any()) { throw new ConflictException("Bell schedule slot overlaps with an existing slot or has duplicate order/teaching period number."); }

            await EnsureNoSlotCollision(request.BellScheduleDayId, request.StartTime, request.EndTime, null, cancellationToken);

            var slot = new BellScheduleSlot
            {
                Id = Guid.NewGuid().ToString(),
                BellScheduleDayId = request.BellScheduleDayId,
                SlotOrder = request.SlotOrder,
                SlotType = request.SlotType,
                TeachingPeriodNumber = request.TeachingPeriodNumber,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.BellScheduleSlots.Add(slot);
            await _context.SaveChangesAsync(cancellationToken);

            return MapSlot(slot);
        }

        //=======================
        public async Task<BellScheduleSlotDto> UpdateSlotAsync(string bellScheduleSlotId, BellScheduleSlotUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateSlot(request);

            var slot = await _context.BellScheduleSlots.FirstOrDefaultAsync(x => x.Id == bellScheduleSlotId && !x.IsDeleted, cancellationToken);
            if (slot == null) throw new NotFoundException("Bell schedule slot not found.");

            await EnsureNoSlotCollision(slot.BellScheduleDayId, request.StartTime, request.EndTime, slot.Id, cancellationToken);

            slot.SlotOrder = request.SlotOrder;
            slot.SlotType = request.SlotType;
            slot.TeachingPeriodNumber = request.TeachingPeriodNumber;
            slot.StartTime = request.StartTime;
            slot.EndTime = request.EndTime;
            slot.UpdatedByUserId = actorUserId;
            slot.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapSlot(slot);
        }

        //=======================
        public async Task DeleteSlotAsync(string bellScheduleSlotId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var slot = await _context.BellScheduleSlots.FirstOrDefaultAsync(x => x.Id == bellScheduleSlotId && !x.IsDeleted, cancellationToken);
            if (slot == null) throw new NotFoundException("Bell schedule slot not found.");

            slot.IsDeleted = true;
            slot.DeletedByUserId = actorUserId;
            slot.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<List<BellScheduleSlotDto>> GetSlotsByDayAsync(string bellScheduleDayId, CancellationToken cancellationToken = default)
        {
            return await _context.BellScheduleSlots.AsNoTracking()
                .Where(x => x.BellScheduleDayId == bellScheduleDayId && !x.IsDeleted)
                .OrderBy(x => x.SlotOrder)
                .ThenBy(x => x.StartTime)
                .Select(x => MapSlot(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public Task<bool> ValidateDayOwnershipAsync(string schoolId, string bellScheduleDayId, CancellationToken cancellationToken = default)
        {
            return _context.BellScheduleDays.AsNoTracking().AnyAsync(x => x.Id == bellScheduleDayId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }

        //=======================
        public Task<bool> ValidateSlotOwnershipAsync(string schoolId, string bellScheduleSlotId, CancellationToken cancellationToken = default)
        {
            return _context.BellScheduleSlots.AsNoTracking().AnyAsync(x => x.Id == bellScheduleSlotId && !x.IsDeleted && x.BellScheduleDay != null && x.BellScheduleDay.SchoolId == schoolId && !x.BellScheduleDay.IsDeleted, cancellationToken);
        }

        //=======================
        private async Task EnsureNoSlotCollision(string bellScheduleDayId, TimeOnly start, TimeOnly end, string? excludeSlotId, CancellationToken cancellationToken)
        {
            var overlapping = await _context.BellScheduleSlots.AsNoTracking()
                .Where(x => x.BellScheduleDayId == bellScheduleDayId && !x.IsDeleted && (excludeSlotId == null || x.Id != excludeSlotId))
                .AnyAsync(x => start < x.EndTime && end > x.StartTime, cancellationToken);

            if (overlapping)
                throw new ConflictException("Bell schedule slot overlaps with an existing slot.");
        }

        //=======================
        private static void ValidateSlot(BellScheduleSlotUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.BellScheduleDayId)) throw new ValidationException("Bell schedule day id is required.");
            if (request.StartTime >= request.EndTime) throw new ValidationException("Slot start time must be before end time.");
            if (request.SlotType == Models.Enums.BellScheduleSlotType.Teaching && (!request.TeachingPeriodNumber.HasValue || request.TeachingPeriodNumber <= 0))
                throw new ValidationException("Teaching period number is required for teaching slots.");
        }

        //=======================
        private static BellScheduleDayDto MapDay(BellScheduleDay x)
        {
            return new BellScheduleDayDto
            {
                BellScheduleDayId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                Weekday = x.Weekday,
                IsWorkingDay = x.IsWorkingDay,
                Slots = x.BellScheduleSlots.Where(s => !s.IsDeleted).OrderBy(s => s.SlotOrder).ThenBy(s => s.StartTime).Select(MapSlot).ToList()
            };
        }

        //=======================
        private static BellScheduleSlotDto MapSlot(BellScheduleSlot x)
        {
            return new BellScheduleSlotDto
            {
                BellScheduleSlotId = x.Id,
                BellScheduleDayId = x.BellScheduleDayId,
                SlotOrder = x.SlotOrder,
                SlotType = x.SlotType,
                TeachingPeriodNumber = x.TeachingPeriodNumber,
                StartTime = x.StartTime,
                EndTime = x.EndTime
            };
        }
    }
}
