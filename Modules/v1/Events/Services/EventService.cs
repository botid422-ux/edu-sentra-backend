using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Events.Models.Dtos;
using SchoolManagement.Modules.v1.Events.Models.Entities;
using SchoolManagement.Modules.v1.Events.Models.Enums;

namespace SchoolManagement.Modules.v1.Events.Services
{
    public class EventService
    {
        private readonly ApplicationDbContext _context;

        public EventService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<EventDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.Events.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.EventDate)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<EventDto> GetByIdAsync(string eventId, string? schoolId = null, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Events.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == eventId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");
            return MapDto(entity);
        }

        //=======================
        public async Task<EventDto> CreateAsync(EventUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = new Event
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                EventDate = request.EventDate,
                VisibilityType = request.VisibilityType,
                AllowStudentUploads = request.AllowStudentUploads,
                StudentUploadsCloseAt = request.StudentUploadsCloseAt,
                PublicationStatus = ContentPublicationStatus.PendingApproval,
                CreatedByUserId = actorUserId,
                IsDeleted = false
            };

            _context.Events.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<EventDto> UpdateAsync(string eventId, string? schoolId, EventUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = await _context.Events.FirstOrDefaultAsync(x => x.Id == eventId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.Title = request.Title.Trim();
            entity.Description = request.Description?.Trim();
            entity.EventDate = request.EventDate;
            entity.VisibilityType = request.VisibilityType;
            entity.AllowStudentUploads = request.AllowStudentUploads;
            entity.StudentUploadsCloseAt = request.StudentUploadsCloseAt;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<EventDto> PublishAsync(string eventId, string? schoolId, string publishedByUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(publishedByUserId))
                throw new ValidationException("PublishedByUserId is required.");

            var entity = await _context.Events.FirstOrDefaultAsync(x => x.Id == eventId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.PublicationStatus = ContentPublicationStatus.Published;
            entity.PublishedByUserId = publishedByUserId;
            entity.PublishedAt = DateAndTime.NP;
            entity.UpdatedByUserId = publishedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task DeleteAsync(string eventId, string? schoolId, string deletedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Events.FirstOrDefaultAsync(x => x.Id == eventId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.IsDeleted = true;
            entity.DeletedByUserId = deletedByUserId;
            entity.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        private static void ValidateUpsertRequest(EventUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId))
                throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ValidationException("Title is required.");
        }

        //=======================
        private static EventDto MapDto(Event x)
        {
            return new EventDto
            {
                EventId = x.Id,
                SchoolId = x.SchoolId,
                Title = x.Title,
                Description = x.Description,
                EventDate = x.EventDate,
                VisibilityType = x.VisibilityType,
                AllowStudentUploads = x.AllowStudentUploads,
                StudentUploadsCloseAt = x.StudentUploadsCloseAt,
                PublicationStatus = x.PublicationStatus,
                CreatedByUserId = x.CreatedByUserId,
                PublishedByUserId = x.PublishedByUserId,
                PublishedAt = x.PublishedAt
            };
        }
    }
}
