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
    public class AcademicYearService
    {
        private readonly ApplicationDbContext _context;

        public AcademicYearService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<AcademicYearDtos>> GetAllAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.AcademicYears.AsNoTracking()
                .Where(x =>x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.StartDate)
                .Select(x => new AcademicYearDtos
                {
                    Id = x.Id,
                    SchoolId = x.SchoolId,
                    Name = x.Name,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    Status = x.Status,
                    PublishedAt = x.PublishedAt,
                    PublishedByUserId= x.PublishedByUserId,
                    ClosedAt = x.ClosedAt,
                    ClosedByUserId = x.ClosedByUserId
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<object> GetByIdAsync(string academicYearId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicYears.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == academicYearId && !x.IsDeleted, cancellationToken);

            if (entity == null) throw new NotFoundException("Academic year not found.");

            return new
            {
                entity.Id,
                entity.SchoolId,
                entity.Name,
                entity.StartDate,
                entity.EndDate,
                entity.Status,
                entity.PublishedByUserId,
                entity.PublishedAt,
                entity.ClosedByUserId,
                entity.ClosedAt
            };
        }

        //=======================
        public async Task<object> CreateAsync(string schoolId, object requestDto, CancellationToken cancellationToken = default)
        {
            var request = ConvertDto<AcademicYearUpsertDto>(requestDto);
            ValidateRequest(request);

            var entity = new AcademicYear
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                Name = request.Name.Trim(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = AcademicYearStatus.Draft
            };

            _context.AcademicYears.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> UpdateAsync(string academicYearId, object requestDto, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicYears.FirstOrDefaultAsync(x => x.Id == academicYearId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Academic year not found.");

            var request = ConvertDto<AcademicYearUpsertDto>(requestDto);
            ValidateRequest(request);

            if (entity.Status == AcademicYearStatus.Closed)
            {
                throw new ConflictException("Closed academic year cannot be updated.");
            }

            entity.Name = request.Name.Trim();
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> PublishAsync(string academicYearId, string publishedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicYears.FirstOrDefaultAsync(x => x.Id == academicYearId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Academic year not found.");

            var currentlyPublished = await _context.AcademicYears
                .Where(x => x.SchoolId == entity.SchoolId && x.Id != entity.Id && x.Status == AcademicYearStatus.Published && !x.IsDeleted)
                .ToListAsync(cancellationToken);

            foreach (var item in currentlyPublished)
            {
                item.Status = AcademicYearStatus.Closed;
                item.ClosedByUserId = publishedByUserId;
                item.ClosedAt = DateAndTime.NP;
            }

            entity.Status = AcademicYearStatus.Published;
            entity.PublishedByUserId = publishedByUserId;
            entity.PublishedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> CloseAsync(string academicYearId, string closedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicYears.FirstOrDefaultAsync(x => x.Id == academicYearId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Academic year not found.");

            entity.Status = AcademicYearStatus.Closed;
            entity.ClosedByUserId = closedByUserId;
            entity.ClosedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> CopyFromPreviousYearAsync(string schoolId, string sourceAcademicYearId, object requestDto, CancellationToken cancellationToken = default)
        {
            var sourceYear = await _context.AcademicYears.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == sourceAcademicYearId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
            if (sourceYear == null) throw new NotFoundException("Source academic year not found.");

            var request = ConvertDto<AcademicYearUpsertDto>(requestDto);
            ValidateRequest(request);

            var newYear = new AcademicYear
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                Name = request.Name.Trim(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Status = AcademicYearStatus.Draft
            };

            _context.AcademicYears.Add(newYear);
            await _context.SaveChangesAsync(cancellationToken);

            var sourceClasses = await _context.AcademicClasses.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == sourceAcademicYearId)
                .ToListAsync(cancellationToken);

            var classIdMap = new Dictionary<string, string>();

            foreach (var sourceClass in sourceClasses)
            {
                var newClassId = Guid.NewGuid().ToString();
                classIdMap[sourceClass.Id] = newClassId;

                _context.AcademicClasses.Add(new AcademicClass
                {
                    Id = newClassId,
                    SchoolId = schoolId,
                    AcademicYearId = newYear.Id,
                    Name = sourceClass.Name,
                    SortOrder = sourceClass.SortOrder,
                    TotalPeriodsPerWeek = sourceClass.TotalPeriodsPerWeek,
                    IsActive = sourceClass.IsActive
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            var sourceSections = await _context.Sections.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == sourceAcademicYearId)
                .ToListAsync(cancellationToken);

            foreach (var sourceSection in sourceSections)
            {
                if (!classIdMap.TryGetValue(sourceSection.AcademicClassId, out var mappedClassId)) continue;

                _context.Sections.Add(new Section
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = schoolId,
                    AcademicYearId = newYear.Id,
                    AcademicClassId = mappedClassId,
                    Name = sourceSection.Name,
                    IsDefault = sourceSection.IsDefault,
                    IsActive = sourceSection.IsActive
                });
            }

            var sourceSubjects = await _context.Subjects.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == sourceAcademicYearId)
                .ToListAsync(cancellationToken);

            foreach (var sourceSubject in sourceSubjects)
            {
                if (!classIdMap.TryGetValue(sourceSubject.AcademicClassId, out var mappedClassId)) continue;

                _context.Subjects.Add(new Subject
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = schoolId,
                    AcademicYearId = newYear.Id,
                    AcademicClassId = mappedClassId,
                    Name = sourceSubject.Name,
                    SubjectType = sourceSubject.SubjectType,
                    CreditHours = sourceSubject.CreditHours,
                    HasPractical = sourceSubject.HasPractical,
                    IsActive = sourceSubject.IsActive
                });
            }

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(newYear.Id, cancellationToken);
        }

        //=======================
        public async Task<object?> GetActiveAcademicYearAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.AcademicYears.AsNoTracking()
                .FirstOrDefaultAsync(x => x.SchoolId == schoolId && x.Status == AcademicYearStatus.Published && !x.IsDeleted, cancellationToken);

            if (entity == null) return null;

            return new
            {
                entity.Id,
                entity.SchoolId,
                entity.Name,
                entity.StartDate,
                entity.EndDate,
                entity.Status
            };
        }

        //=======================
        public Task<bool> ValidateAcademicYearOwnershipAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return _context.AcademicYears.AsNoTracking()
                .AnyAsync(x => x.Id == academicYearId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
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
        private static void ValidateRequest(AcademicYearUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new ValidationException("Academic year name is required.");
            if (request.StartDate > request.EndDate) throw new ValidationException("Start date cannot be after end date.");
        }
    }
}
