using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Schools.Services
{
    public class GuardianRelationshipTypeService
    {
        private readonly ApplicationDbContext _context;

        public GuardianRelationshipTypeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GuardianRelationshipTypeDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.GuardianRelationshipTypes.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.IsDefault)
                .ThenBy(x => x.Name)
                .Select(x => new GuardianRelationshipTypeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    IsDefault = x.IsDefault
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<GuardianRelationshipTypeDto> CreateAsync(string schoolId, CreateGuardianRelationshipTypeRequestDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new ValidationException("Relationship name is required.");

            var exists = await _context.GuardianRelationshipTypes.AsNoTracking()
                .AnyAsync(x => x.SchoolId == schoolId && !x.IsDeleted && x.Name.ToLower() == request.Name.Trim().ToLower(), cancellationToken);
            if (exists) throw new ConflictException("Relationship type already exists.");

            var entity = new GuardianRelationshipType
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                Name = request.Name.Trim(),
                IsDefault = false,
                IsActive = true,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.GuardianRelationshipTypes.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return new GuardianRelationshipTypeDto
            {
                Id = entity.Id,
                Name = entity.Name,
                IsDefault = entity.IsDefault
            };
        }

        public async Task<GuardianRelationshipTypeDto> UpdateAsync(string guardianRelationshipTypeId, CreateGuardianRelationshipTypeRequestDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new ValidationException("Relationship name is required.");

            var entity = await _context.GuardianRelationshipTypes.FirstOrDefaultAsync(x => x.Id == guardianRelationshipTypeId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian relationship type not found.");

            entity.Name = request.Name.Trim();
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return new GuardianRelationshipTypeDto
            {
                Id = entity.Id,
                Name = entity.Name,
                IsDefault = entity.IsDefault
            };
        }

        public async Task DeleteAsync(string guardianRelationshipTypeId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.GuardianRelationshipTypes.FirstOrDefaultAsync(x => x.Id == guardianRelationshipTypeId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian relationship type not found.");

            if (entity.IsDefault) throw new ConflictException("Default relationship type cannot be deleted.");

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.DeletedByUserId = actorUserId;
            entity.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> ValidateOwnershipAsync(string schoolId, string guardianRelationshipTypeId, CancellationToken cancellationToken = default)
        {
            return _context.GuardianRelationshipTypes.AsNoTracking()
                .AnyAsync(x => x.Id == guardianRelationshipTypeId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }
    }
}
