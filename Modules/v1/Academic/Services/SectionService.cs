using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace SchoolManagement.Modules.v1.Academic.Services
{
    public class SectionService
    {
        private readonly ApplicationDbContext _context;

        public SectionService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<SectionDtos>> GetByClassAsync(string classId, CancellationToken cancellationToken = default)
        {
            return await _context.Sections.AsNoTracking()
                .Where(x => x.AcademicClassId == classId)
                .OrderBy(x => x.Name)
                .Select(x => new SectionDtos
                {
                    Id=x.Id,
                    SchoolId =x.SchoolId,
                    AcademicYearId= x.AcademicYearId,
                    AcademicClassId = x.AcademicClassId,
                    Name = x.Name,
                    IsDefault = x.IsDefault,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<SectionAllDetailDto> GetByIdAsync(string sectionId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Sections.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sectionId, cancellationToken);
            if (entity == null) throw new NotFoundException("Section not found.");

            return new SectionAllDetailDto
            {
                Id = entity.Id,
                SchoolId = entity.SchoolId,
                AcademicYearId = entity.AcademicYearId,
                AcademicClassId = entity.AcademicClassId,
                Name = entity.Name,
                IsDefault = entity.IsDefault,
                IsActive = entity.IsActive,
                totalStudent = _context.Students.Count(x => x.Id == sectionId).ToString(),
                totalSubjects = _context.Subjects.Count(x => x.Id == sectionId).ToString(),
                totalTeacherAssigned = _context.ClassTeacherAssignments.Count(x => x.SectionId == sectionId && x.IsActive).ToString(),
                Students= _context.Students.Where(x => x.Id == sectionId).Select(s => new LookupDto { ProfilePictureId=s.ApplicationUser.ProfilePhotoFileId, Id=s.Id, Name=s.ApplicationUser.FullName, Roll_NO=s.RollNumber }).ToList<object>(),
                Teachers= _context.ClassTeacherAssignments.Where(x => x.SectionId == sectionId && x.IsActive)
                            .Join(_context.Teachers, cta => cta.TeacherId, t => t.Id, (cta, t) => new { t.ApplicationUser.ProfilePhotoFileId, t.Id, t.ApplicationUser.FullName })
                            .Select(t => new LookupDto { ProfilePictureId = t.ProfilePhotoFileId, Id = t.Id, Name = t.FullName }).ToList<object>(), 
                Subjects= _context.Subjects.Where(x => x.Id == sectionId).Select(s => new LookupDto { Id = s.Id, Name = s.Name }).ToList<object>()  
            };
        }
            
        

        //=======================
        public async Task<object> CreateAsync(string classId, object requestDto, CancellationToken cancellationToken = default)
        {

            var academicClass = await _context.AcademicClasses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
            if (academicClass == null) { throw new NotFoundException("Academic class not found."); }
            var academicYearId = academicClass.AcademicYearId;
            var schoolId = academicClass.SchoolId;

            var hasDirectEnrollments = await _context.Enrollment
                .AsNoTracking()
                .AnyAsync(x => x.AcademicClassId == classId 
                            && x.AcademicYearId == academicYearId 
                            && x.SchoolId == schoolId 
                            && x.SectionId == null 
                            && x.Status == EnrollmentStatus.Active, cancellationToken);

            if (hasDirectEnrollments)
            {
                throw new ValidationException("Cannot create section: students are enrolled directly to this class.");
            }

            var request = ConvertDto<SectionUpsertDto>(requestDto);
            ValidateRequest(request);

            var entity = new Section
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                AcademicYearId = academicYearId,
                AcademicClassId = classId,
                Name = request.Name.Trim(),
                IsDefault = request.IsDefault,
                IsActive = request.IsActive
            };

            _context.Sections.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> UpdateAsync(string sectionId, object requestDto, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Sections.FirstOrDefaultAsync(x => x.Id == sectionId, cancellationToken);
            if (entity == null) throw new NotFoundException("Section not found.");

            var request = ConvertDto<SectionUpsertDto>(requestDto);
            ValidateRequest(request);

            entity.Name = request.Name.Trim();
            entity.IsDefault = request.IsDefault;
            entity.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task DeleteAsync(string sectionId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Sections.FirstOrDefaultAsync(x => x.Id == sectionId, cancellationToken);
            if (entity == null) throw new NotFoundException("Section not found.");

            entity.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task AssignClassTeacherAsync(string sectionId, string teacherId, string assignedByUserId, CancellationToken cancellationToken = default)
        {
            var section = await _context.Sections.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sectionId, cancellationToken);
            if (section == null) throw new NotFoundException("Section not found.");

            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == teacherId && x.SchoolId == section.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (teacher == null) throw new NotFoundException("Teacher not found.");

            var existing = await _context.ClassTeacherAssignments
                .FirstOrDefaultAsync(x => x.SectionId == sectionId, cancellationToken);

            if (existing == null)
            {
                _context.ClassTeacherAssignments.Add(new ClassTeacherAssignment
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = section.SchoolId,
                    AcademicYearId = section.AcademicYearId,
                    SectionId = sectionId,
                    TeacherId = teacherId,
                    AssignedByUserId = assignedByUserId,
                    AssignedAt = DateAndTime.NP,
                    IsActive = true
                });
            }
            else
            {
                existing.TeacherId = teacherId;
                existing.AssignedByUserId = assignedByUserId;
                existing.AssignedAt = DateAndTime.NP;
                existing.IsActive = true;
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task RemoveClassTeacherAsync(string sectionId, string removedByUserId, CancellationToken cancellationToken = default)
        {
            var existing = await _context.ClassTeacherAssignments
                .FirstOrDefaultAsync(x => x.SectionId == sectionId && x.IsActive, cancellationToken);

            if (existing == null) return;

            existing.IsActive = false;
            existing.UpdatedByUserId = removedByUserId;
            existing.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<List<object>> GetSectionLookupAsync(string schoolId, string academicYearId, string classId, CancellationToken cancellationToken = default)
        {
            return await _context.Sections.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.AcademicClassId == classId && x.IsActive)
                .OrderBy(x => x.Name)
                .Select(x => (object)new LookupDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public Task<bool> ValidateSectionOwnershipAsync(string schoolId, string sectionId, CancellationToken cancellationToken = default)
        {
            return _context.Sections.AsNoTracking()
                .AnyAsync(x => x.Id == sectionId && x.SchoolId == schoolId, cancellationToken);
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
        private static void ValidateRequest(SectionUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Name)) throw new ValidationException("Section name is required.");
        }
    }
}
