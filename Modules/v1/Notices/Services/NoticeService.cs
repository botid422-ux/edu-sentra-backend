using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Notices.Models.Dtos;
using SchoolManagement.Modules.v1.Notices.Models.Entities;
using SchoolManagement.Modules.v1.Notices.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Notices.Services
{
    public class NoticeService
    {
        private readonly ApplicationDbContext _context;

        public NoticeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NoticeDto>> GetBySchoolAsync(string schoolId, bool onlyPublished = false, bool onlyActiveNow = false, CancellationToken cancellationToken = default)
        {
            var query = _context.Notices.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted);

            if (onlyPublished)
            {
                query = query.Where(x => x.IsPublished);
            }

            if (onlyActiveNow)
            {
                var now = DateAndTime.NP;
                query = query.Where(x => x.IsPublished
                                      && (!x.PublishAt.HasValue || x.PublishAt <= now)
                                      && (!x.ExpireAt.HasValue || x.ExpireAt >= now));
            }

            return await query
                .Include(x => x.NoticeAttachments)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<NoticeDto> GetByIdAsync(string noticeId, string? schoolId = null, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Notices.AsNoTracking()
                .Include(x => x.NoticeAttachments)
                .FirstOrDefaultAsync(x => x.Id == noticeId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Notice not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");
            return MapDto(entity);
        }

        public async Task<NoticeDto> CreateAsync(NoticeUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = new Notice
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                Title = request.Title.Trim(),
                Body = request.Body.Trim(),
                VisibilityType = request.VisibilityType,
                PublishAt = request.PublishAt,
                ExpireAt = request.ExpireAt,
                IsPublished = false,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.Notices.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            await ReplaceAttachmentsAsync(entity.Id, request.FileIds, actorUserId, cancellationToken);

            return await GetByIdAsync(entity.Id, null, cancellationToken);
        }

        public async Task<NoticeDto> UpdateAsync(string noticeId, string? schoolId, NoticeUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = await _context.Notices
                .FirstOrDefaultAsync(x => x.Id == noticeId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Notice not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.Title = request.Title.Trim();
            entity.Body = request.Body.Trim();
            entity.VisibilityType = request.VisibilityType;
            entity.PublishAt = request.PublishAt;
            entity.ExpireAt = request.ExpireAt;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            await ReplaceAttachmentsAsync(entity.Id, request.FileIds, actorUserId, cancellationToken);

            return await GetByIdAsync(entity.Id, null, cancellationToken);
        }

        public async Task<NoticeDto> PublishAsync(string noticeId, string? schoolId, NoticePublishDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.PublishedByUserId))
                throw new ValidationException("PublishedByUserId is required.");

            var entity = await _context.Notices
                .FirstOrDefaultAsync(x => x.Id == noticeId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Notice not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.IsPublished = true;
            entity.PublishedByUserId = request.PublishedByUserId;
            entity.PublishedAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.PublishedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, null, cancellationToken);
        }

        public async Task<NoticeDto> UnPublishAsync(string noticeId, string? schoolId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Notices
                .FirstOrDefaultAsync(x => x.Id == noticeId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Notice not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.IsPublished = false;
            entity.PublishedByUserId = null;
            entity.PublishedAt = null;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, null, cancellationToken);
        }

        public async Task DeleteAsync(string noticeId, string? schoolId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Notices
                .FirstOrDefaultAsync(x => x.Id == noticeId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Notice not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && entity.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            entity.IsDeleted = true;
            entity.DeletedByUserId = actorUserId;
            entity.DeletedAt = DateAndTime.NP;
            entity.IsPublished = false;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> ValidateNoticeOwnershipAsync(string schoolId, string noticeId, CancellationToken cancellationToken = default)
        {
            return _context.Notices.AsNoTracking()
                .AnyAsync(x => x.Id == noticeId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }

        private async Task ReplaceAttachmentsAsync(string noticeId, IEnumerable<string>? fileIds, string actorUserId, CancellationToken cancellationToken)
        {
            var existing = await _context.NoticesAttachment
                .Where(x => x.NoticeId == noticeId)
                .ToListAsync(cancellationToken);

            if (existing.Count > 0)
            {
                _context.NoticesAttachment.RemoveRange(existing);
            }

            var normalized = fileIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList() ?? [];
            foreach (var fileId in normalized)
            {
                _context.NoticesAttachment.Add(new NoticeAttachment
                {
                    Id = Guid.NewGuid().ToString(),
                    NoticeId = noticeId,
                    FileId = fileId,
                    CreatedByUserId = actorUserId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private static void ValidateUpsertRequest(NoticeUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.Title)) throw new ValidationException("Title is required.");
            if (string.IsNullOrWhiteSpace(request.Body)) throw new ValidationException("Body is required.");
            if (request.PublishAt.HasValue && request.ExpireAt.HasValue && request.PublishAt > request.ExpireAt)
                throw new ValidationException("PublishAt cannot be after ExpireAt.");
        }

        private static NoticeDto MapDto(Notice x)
        {
            return new NoticeDto
            {
                NoticeId = x.Id,
                SchoolId = x.SchoolId,
                Title = x.Title,
                Body = x.Body,
                VisibilityType = x.VisibilityType,
                PublishAt = x.PublishAt,
                ExpireAt = x.ExpireAt,
                IsPublished = x.IsPublished,
                PublishedByUserId = x.PublishedByUserId,
                PublishedAt = x.PublishedAt,
                Attachments = x.NoticeAttachments.Select(a => new NoticeAttachmentDto
                {
                    NoticeAttachmentId = a.Id,
                    FileId = a.FileId
                }).ToList()
            };
        }
    }
}
