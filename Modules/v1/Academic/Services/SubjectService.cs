using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Academic.Models.Dtos;
using SchoolManagement.Modules.v1.Academic.Models.Entities;
using SchoolManagement.Modules.v1.Academic.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace SchoolManagement.Modules.v1.Academic.Services
{
    public class SubjectService
    {
        private readonly ApplicationDbContext _context;

        public SubjectService(ApplicationDbContext context)
        {
            _context = context;
        }






        //=======================
        public async Task<object> GetAcademicSubjectsAsync(string classId, CancellationToken cancellationToken = default)
        {
            var classExist = await _context.AcademicClasses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
            if(classExist == null) throw new NotFoundException("Class not found.");

            var defaultSubjects = AcademicSubjects.subjects.Where(w=>w.Key==classExist.SortOrder).Select(l => new {Subjects = l.Value }).ToList();

            return defaultSubjects;
        }






        //=======================
        public async Task<object> GetByClassAsync(string classId, CancellationToken cancellationToken = default)
        {
            var classEntity = await _context.AcademicClasses.AsNoTracking()
                                                            .FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
            if (classEntity == null) throw new NotFoundException("Class not found.");

            var subjects = await _context.Subjects.AsNoTracking()
                                        .Where(x => x.AcademicClassId == classId)
                                        .Select(x=> new {
                                            x.Id,
                                            x.Name,                                            
                                            x.IsActive
                                        })
                                        .OrderBy(x => x.Name)                       
                                        .ToListAsync(cancellationToken);
            return subjects;
           
            
        }

        //=======================
        public async Task<object> GetByIdAsync(string subjectId, CancellationToken cancellationToken = default)
        {
            var subject= await _context.Subjects.AsNoTracking().FirstOrDefaultAsync(x => x.Id == subjectId, cancellationToken);
            if (subject == null) throw new NotFoundException("Subject not found.");

            var teacherAssignment = await _context.TeacherSubjectAssignments.AsNoTracking()
                                                                                .Include(a => a.Teacher)
                                                                                .ThenInclude(t=> t.ApplicationUser)
                                                                                .Where(a => a.SubjectId == subject.Id && a.IsActive)
                                                                                .Select(a => new { 
                                                                                    a.TeacherId,
                                                                                    a.Teacher.ApplicationUser.FullName,
                                                                                    a.Teacher.ApplicationUser.ProfilePhotoFileId
                                                                                })
                                                                               .FirstOrDefaultAsync(cancellationToken);
            return new
            {
                subject.Id,
                subject.SchoolId,
                subject.AcademicYearId,
                subject.AcademicClassId,
                subject.Name,
                subject.SubjectType,
                subject.CreditHours,
                subject.HasPractical,
                subject.IsActive,
                teacherAssignment   
            };
        }

        //=======================
        public async Task<object> CreateAsync(string classId, SubjectUpsertDto request, CancellationToken cancellationToken = default)
        {
            var classExists = await _context.AcademicClasses.AsNoTracking()
                                                            .AnyAsync(x => x.Id == classId, cancellationToken);
            var schoolId = await _context.AcademicClasses.AsNoTracking()
                                                            .Where(x => x.Id == classId)
                                                            .Select(x => x.SchoolId)
                                                            .FirstOrDefaultAsync(cancellationToken);
            var academicYearId = await _context.AcademicClasses.AsNoTracking()
                                                            .Where(x => x.Id == classId)
                                                            .Select(x => x.AcademicYearId)
                                                            .FirstOrDefaultAsync(cancellationToken);

            if (!classExists || schoolId==null || academicYearId==null  ) throw new NotFoundException("Class not found.");
                       
            ValidateRequest(request);
            var existSubject = await _context.Subjects.AnyAsync(x => x.Name == request.Name && x.AcademicClassId == classId);
            if (existSubject) throw new ValidationException("A subject with the same name already exists in this class.");

            var entity = new Subject
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                AcademicYearId = academicYearId,
                AcademicClassId = classId,
                Name = request.Name.Trim().ToLower(),
                SubjectType = request.SubjectType,
                CreditHours = request.CreditHours,
                HasPractical = request.HasPractical,
                IsActive = request.IsActive
            };
            _context.Subjects.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task<object> UpdateAsync(string subjectId, SubjectUpsertDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Subjects.FirstOrDefaultAsync(x => x.Id == subjectId, cancellationToken);
            if (entity == null) throw new NotFoundException("Subject not found.");
            
            ValidateRequest(request);

            entity.Name = request.Name.Trim();
            entity.SubjectType = request.SubjectType;
            entity.CreditHours = request.CreditHours;
            entity.HasPractical = request.HasPractical;
            entity.IsActive = request.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        //=======================
        public async Task DeleteAsync(string subjectId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Subjects.FirstOrDefaultAsync(x => x.Id == subjectId, cancellationToken);
            if (entity == null) throw new NotFoundException("Subject not found.");
            entity.IsActive = false;
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task AssignTeacherAsync(string subjectId, string teacherId, string assignedByUserId, CancellationToken cancellationToken = default)
        {
            var subject = await _context.Subjects.AsNoTracking().FirstOrDefaultAsync(x => x.Id == subjectId, cancellationToken);
            if (subject == null) throw new NotFoundException("Subject not found.");

            var teacher = await _context.Teachers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == teacherId && x.SchoolId == subject.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (teacher == null) throw new NotFoundException("Teacher not found.");

            var sectionId = await _context.Sections.AsNoTracking()
                                                    .Where(x => x.SchoolId == subject.SchoolId && x.AcademicYearId == subject.AcademicYearId && x.AcademicClassId == subject.AcademicClassId && x.IsActive)
                                                    .Select(x => x.Id)
                                                    .FirstOrDefaultAsync(cancellationToken);
                      

            var existing = await _context.TeacherSubjectAssignments.FirstOrDefaultAsync(x => x.SubjectId == subjectId && x.TeacherId==teacherId, cancellationToken);
            if (existing!=null) { throw new ValidationException("This teacher is already assigned to this subject."); }

            var newAssignment = new TeacherSubjectAssignment
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = subject.SchoolId,
                AcademicYearId = subject.AcademicYearId,
                AcademicClassId = subject.AcademicClassId,
                SectionId = sectionId??"",
                SubjectId = subject.Id,
                TeacherId = teacher.Id,
                IsActive = true,
                CreatedByUserId = assignedByUserId,
                CreatedAt = DateAndTime.NP
            };
            _context.TeacherSubjectAssignments.Add(newAssignment);
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task RemoveTeacherAssignmentAsync(string subjectId, string teacherId,  string removedByUserId, CancellationToken cancellationToken = default)
        {
            var subjectTeacherassignment = await _context.TeacherSubjectAssignments.Where(x => x.SubjectId == subjectId && x.TeacherId == teacherId && x.IsActive)
                                                                      .FirstOrDefaultAsync();
            if (subjectTeacherassignment == null) throw new NotFoundException("Teacher  is not assigned to this Subject.");
            subjectTeacherassignment.IsActive = false;
            subjectTeacherassignment.UpdatedByUserId = removedByUserId;
            subjectTeacherassignment.UpdatedAt = DateAndTime.NP;      
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<List<object>> GetSubjectLookupAsync(string schoolId, string academicYearId, string classId, CancellationToken cancellationToken = default)
        {
            return await _context.Subjects.AsNoTracking()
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
        public async Task<AssignDefaultSubjectsResultDto> AssignDefaultSubjectsAsync(string classId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var classEntity = await _context.AcademicClasses.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == classId, cancellationToken);
            if (classEntity == null) throw new NotFoundException("Class not found.");

            if (!AcademicSubjects.subjects.TryGetValue(classEntity.SortOrder, out var defaultSubjectNames))
                throw new NotFoundException("No default subjects configured for this class level.");

            var existingSubjectNames = await _context.Subjects
                .Where(x => x.AcademicClassId == classId)
                .Select(x => x.Name)
                .ToListAsync(cancellationToken);

            var existingSet = new HashSet<string>(existingSubjectNames, StringComparer.OrdinalIgnoreCase);

            var created = new List<string>();
            var skipped = new List<string>();

            foreach (var subjectName in defaultSubjectNames)
            {
                var normalized = subjectName.Trim().ToLower();
                if (existingSet.Contains(normalized))
                {
                    skipped.Add(subjectName);
                    continue;
                }

                var entity = new Subject
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = classEntity.SchoolId,
                    AcademicYearId = classEntity.AcademicYearId,
                    AcademicClassId = classId,
                    Name = normalized,
                    SubjectType = SubjectType.Compulsory,
                    CreditHours = 0,
                    HasPractical = false,
                    IsActive = true,
                    CreatedByUserId = actorUserId,
                    CreatedAt = DateAndTime.NP
                };
                _context.Subjects.Add(entity);
                created.Add(subjectName);
            }

            await _context.SaveChangesAsync(cancellationToken);

            return new AssignDefaultSubjectsResultDto
            {
                CreatedCount = created.Count,
                SkippedCount = skipped.Count,
                CreatedSubjects = created,
                SkippedSubjects = skipped,
                ClassName = classEntity.Name,
                Message = $"Default subjects assigned successfully. {created.Count} created, {skipped.Count} already existed."
            };
        }

        //=======================
        public Task<bool> ValidateSubjectOwnershipAsync(string schoolId, string subjectId, CancellationToken cancellationToken = default)
        {
            return _context.Subjects.AsNoTracking()
                .AnyAsync(x => x.Id == subjectId && x.SchoolId == schoolId, cancellationToken);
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
        private static void ValidateRequest(SubjectUpsertDto request)
        {           
            if (string.IsNullOrWhiteSpace(request.Name)) throw new ValidationException("Subject name is required.");
            if (request.CreditHours < 0) throw new ValidationException("Credit hours cannot be negative.");
            if(!request.SubjectType.Equals(SubjectType.Optional) && !request.SubjectType.Equals(SubjectType.Compulsory)) throw new ValidationException("Optional subjects must have credit hours greater than zero.");

        }
    }
}
