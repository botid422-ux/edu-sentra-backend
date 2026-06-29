using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Events.Models.Dtos;
using SchoolManagement.Modules.v1.Events.Models.Entities;
using SchoolManagement.Modules.v1.Events.Models.Enums;
using SchoolManagement.Modules.v1.Notices.Models.Enums;

namespace SchoolManagement.Modules.v1.Events.Services
{
    public class EventMediaService
    {
        private readonly ApplicationDbContext _context;

        public EventMediaService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<EventMediaDto>> GetByEventAsync(string eventId, string? currentUserId, bool isStaff, CancellationToken cancellationToken = default)
        {
            var query = _context.EventsMedias.AsNoTracking()
                .Where(x => x.EventId == eventId && !x.IsDeleted);

            var userClassIds = new List<string>();
            var userAcademicYearIds = new List<string>();

            if (!isStaff && !string.IsNullOrWhiteSpace(currentUserId))
            {
                var student = await _context.Students.AsNoTracking()
                    .FirstOrDefaultAsync(s => s.ApplicationUserId == currentUserId && !s.IsDeleted, cancellationToken);

                if (student != null)
                {
                    var enrollments = await _context.Enrollment.AsNoTracking()
                        .Where(e => e.StudentId == student.Id && e.Status == SchoolManagement.Modules.v1.Students.Models.Enums.EnrollmentStatus.Active)
                        .ToListAsync(cancellationToken);

                    userClassIds = enrollments.Select(e => e.AcademicClassId).Distinct().ToList();
                    userAcademicYearIds = enrollments.Select(e => e.AcademicYearId).Distinct().ToList();
                }
            }

            var mediaIds = await query
                .Where(m => m.PublicationStatus == ContentPublicationStatus.Published
                    || (!string.IsNullOrWhiteSpace(currentUserId) && m.UploadedByUserId == currentUserId)
                    || isStaff)
                .Where(m => isStaff
                    || m.VisibilityType == VisibilityType.Public
                    || (m.VisibilityType == VisibilityType.Private && m.UploadedByUserId == currentUserId)
                    || (m.VisibilityType == VisibilityType.Class && m.TargetClassId != null && userClassIds.Contains(m.TargetClassId))
                    || (m.VisibilityType == VisibilityType.AcademicYear && m.TargetAcademicYearId != null && userAcademicYearIds.Contains(m.TargetAcademicYearId)))
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if (mediaIds.Count == 0) return new List<EventMediaDto>();

            return await _context.EventsMedias.AsNoTracking()
                .Include(x => x.UploadedByUser)
                .Where(x => mediaIds.Contains(x.Id))
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<List<EventMediaDto>> UploadAsync(EventMediaUpsertDto request, string actorUserId, bool isStudent, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            if (request.VisibilityType == VisibilityType.Class && string.IsNullOrWhiteSpace(request.TargetClassId))
                throw new ValidationException("TargetClassId is required when visibility is Class.");
            if (request.VisibilityType == VisibilityType.AcademicYear && string.IsNullOrWhiteSpace(request.TargetAcademicYearId))
                throw new ValidationException("TargetAcademicYearId is required when visibility is AcademicYear.");

            var eventEntity = await _context.Events.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.EventId && !x.IsDeleted, cancellationToken);
            if (eventEntity == null) throw new NotFoundException("Event not found.");

            var now = DateAndTime.NP;

            if (eventEntity.StudentUploadsCloseAt.HasValue && eventEntity.StudentUploadsCloseAt < now)
                throw new ConflictException("Uploads for this event have closed.");

            if (isStudent && !eventEntity.AllowStudentUploads)
                throw new ForbiddenException("Student uploads are not allowed for this event.");

            var created = new List<EventMediaDto>();

            foreach (var fileId in request.FileIds)
            {
                var entity = new EventMedia
                {
                    Id = Guid.NewGuid().ToString(),
                    EventId = request.EventId,
                    FileId = fileId,
                    MediaType = request.MediaType,
                    UploadedByUserId = actorUserId,
                    VisibilityType = request.VisibilityType,
                    TargetClassId = request.TargetClassId,
                    TargetAcademicYearId = request.TargetAcademicYearId,
                    PublicationStatus = ContentPublicationStatus.PendingApproval,
                    IsDeleted = false,
                    CreatedByUserId = actorUserId
                };

                _context.EventsMedias.Add(entity);
                created.Add(MapDto(entity));
            }

            await _context.SaveChangesAsync(cancellationToken);
            return created;
        }

        //=======================
        public async Task<EventMediaDto> UpdateVisibilityAsync(string eventMediaId, string? schoolId, VisibilityType visibilityType, string? targetClassId, string? targetAcademicYearId, string userId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.EventsMedias.FirstOrDefaultAsync(x => x.Id == eventMediaId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event media not found.");
            if (!string.IsNullOrWhiteSpace(schoolId))
            {
                var eventEntity = await _context.Events.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == entity.EventId, cancellationToken);
                if (eventEntity != null && eventEntity.SchoolId != schoolId)
                    throw new ForbiddenException("You do not have access to this school's data.");
            }

            entity.VisibilityType = visibilityType;
            entity.TargetClassId = targetClassId;
            entity.TargetAcademicYearId = targetAcademicYearId;
            entity.UpdatedByUserId = userId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<EventMediaDto> PublishAsync(string eventMediaId, string? schoolId, string publishedByUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(publishedByUserId))
                throw new ValidationException("PublishedByUserId is required.");

            var entity = await _context.EventsMedias.FirstOrDefaultAsync(x => x.Id == eventMediaId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event media not found.");
            if (!string.IsNullOrWhiteSpace(schoolId))
            {
                var eventEntity = await _context.Events.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == entity.EventId, cancellationToken);
                if (eventEntity != null && eventEntity.SchoolId != schoolId)
                    throw new ForbiddenException("You do not have access to this school's data.");
            }

            entity.PublicationStatus = ContentPublicationStatus.Published;
            entity.PublishedByUserId = publishedByUserId;
            entity.PublishedAt = DateAndTime.NP;
            entity.UpdatedByUserId = publishedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<EventMediaDto> UnPublishAsync(string eventMediaId, string? schoolId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.EventsMedias.FirstOrDefaultAsync(x => x.Id == eventMediaId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event media not found.");
            if (!string.IsNullOrWhiteSpace(schoolId))
            {
                var eventEntity = await _context.Events.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == entity.EventId, cancellationToken);
                if (eventEntity != null && eventEntity.SchoolId != schoolId)
                    throw new ForbiddenException("You do not have access to this school's data.");
            }

            entity.PublicationStatus = ContentPublicationStatus.PendingApproval;
            entity.PublishedByUserId = null;
            entity.PublishedAt = null;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task DeleteAsync(string eventMediaId, string? schoolId, string deletedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.EventsMedias.FirstOrDefaultAsync(x => x.Id == eventMediaId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Event media not found.");
            if (!string.IsNullOrWhiteSpace(schoolId))
            {
                var eventEntity = await _context.Events.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == entity.EventId, cancellationToken);
                if (eventEntity != null && eventEntity.SchoolId != schoolId)
                    throw new ForbiddenException("You do not have access to this school's data.");
            }

            entity.IsDeleted = true;
            entity.DeletedByUserId = deletedByUserId;
            entity.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        private static void ValidateUpsertRequest(EventMediaUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.EventId))
                throw new ValidationException("EventId is required.");
            if (request.FileIds == null || request.FileIds.Count == 0)
                throw new ValidationException("At least one FileId is required.");
        }

        //=======================
        private static EventMediaDto MapDto(EventMedia x)
        {
            return new EventMediaDto
            {
                EventMediaId = x.Id,
                EventId = x.EventId,
                FileId = x.FileId,
                MediaType = x.MediaType,
                UploadedByUserId = x.UploadedByUserId,
                UploadedByUserName = x.UploadedByUser != null ? x.UploadedByUser.FullName : string.Empty,
                UploadedByUserProfilePictureId = x.UploadedByUser != null ? x.UploadedByUser.ProfilePhotoFileId : null,
                UploadedAt = x.CreatedAt,
                VisibilityType = x.VisibilityType,
                TargetClassId = x.TargetClassId,
                TargetAcademicYearId = x.TargetAcademicYearId,
                PublicationStatus = x.PublicationStatus,
                PublishedByUserId = x.PublishedByUserId,
                PublishedAt = x.PublishedAt
            };
        }
    }
}
