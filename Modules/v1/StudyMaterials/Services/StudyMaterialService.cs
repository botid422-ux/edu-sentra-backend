using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.StudyMaterials.Models.Dtos;
using SchoolManagement.Modules.v1.StudyMaterials.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.StudyMaterials.Services
{
    public class StudyMaterialService
    {
        private readonly ApplicationDbContext _context;

        public StudyMaterialService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<StudyMaterialDto>> GetBySchoolAsync(string schoolId, bool onlyPublished = false, CancellationToken cancellationToken = default)
        {
            var query = _context.StudentMaterials.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted);

            if (onlyPublished)
            {
                query = query.Where(x => x.IsPublished);
            }

            return await query
                .Include(x => x.StudyMaterialAttachments)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<StudyMaterialDto> GetByIdAsync(string studyMaterialId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.StudentMaterials.AsNoTracking()
                .Include(x => x.StudyMaterialAttachments)
                .FirstOrDefaultAsync(x => x.Id == studyMaterialId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Study material not found.");
            return MapDto(entity);
        }

        public async Task<StudyMaterialDto> CreateAsync(StudyMaterialUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = new StudyMaterial
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                IsPublished = false,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.StudentMaterials.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            await ReplaceAttachmentsAsync(entity.Id, request.FileIds, actorUserId, cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<StudyMaterialDto> UpdateAsync(string studyMaterialId, StudyMaterialUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = await _context.StudentMaterials
                .FirstOrDefaultAsync(x => x.Id == studyMaterialId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Study material not found.");

            entity.Title = request.Title.Trim();
            entity.Description = request.Description?.Trim();
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            await ReplaceAttachmentsAsync(entity.Id, request.FileIds, actorUserId, cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<StudyMaterialDto> PublishAsync(string studyMaterialId, StudyMaterialPublishDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.PublishedByUserId))
                throw new ValidationException("PublishedByUserId is required.");

            var entity = await _context.StudentMaterials
                .FirstOrDefaultAsync(x => x.Id == studyMaterialId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Study material not found.");

            entity.IsPublished = true;
            entity.PublishedByUserId = request.PublishedByUserId;
            entity.PublishedAt = DateAndTime.NP;
            entity.UpdatedByUserId = request.PublishedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<StudyMaterialDto> UnPublishAsync(string studyMaterialId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.StudentMaterials
                .FirstOrDefaultAsync(x => x.Id == studyMaterialId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Study material not found.");

            entity.IsPublished = false;
            entity.PublishedByUserId = null;
            entity.PublishedAt = null;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task DeleteAsync(string studyMaterialId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.StudentMaterials
                .FirstOrDefaultAsync(x => x.Id == studyMaterialId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Study material not found.");

            entity.IsDeleted = true;
            entity.DeletedByUserId = actorUserId;
            entity.DeletedAt = DateAndTime.NP;
            entity.IsPublished = false;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> ValidateStudyMaterialOwnershipAsync(string schoolId, string studyMaterialId, CancellationToken cancellationToken = default)
        {
            return _context.StudentMaterials.AsNoTracking()
                .AnyAsync(x => x.Id == studyMaterialId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }

        private async Task ReplaceAttachmentsAsync(string studyMaterialId, IEnumerable<string>? fileIds, string actorUserId, CancellationToken cancellationToken)
        {
            var existing = await _context.StudentMaterialAttachments
                .Where(x => x.StudyMaterialId == studyMaterialId)
                .ToListAsync(cancellationToken);

            if (existing.Count > 0)
            {
                _context.StudentMaterialAttachments.RemoveRange(existing);
            }

            var normalized = fileIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList() ?? [];
            foreach (var fileId in normalized)
            {
                _context.StudentMaterialAttachments.Add(new StudyMaterialAttachment
                {
                    Id = Guid.NewGuid().ToString(),
                    StudyMaterialId = studyMaterialId,
                    FileId = fileId,
                    CreatedByUserId = actorUserId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private static void ValidateUpsertRequest(StudyMaterialUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.Title)) throw new ValidationException("Title is required.");
        }

        private static StudyMaterialDto MapDto(StudyMaterial x)
        {
            return new StudyMaterialDto
            {
                StudyMaterialId = x.Id,
                SchoolId = x.SchoolId,
                Title = x.Title,
                Description = x.Description,
                IsPublished = x.IsPublished,
                PublishedByUserId = x.PublishedByUserId,
                PublishedAt = x.PublishedAt,
                Attachments = x.StudyMaterialAttachments.Select(a => new StudyMaterialAttachmentDto
                {
                    StudyMaterialAttachmentId = a.Id,
                    FileId = a.FileId
                }).ToList()
            };
        }
    }
}
