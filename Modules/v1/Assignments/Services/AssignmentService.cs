using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Assignments.Models.Dtos;
using SchoolManagement.Modules.v1.Assignments.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;
using SchoolManagement.Modules.v1.Timetable.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Assignments.Services
{
    public class AssignmentService
    {
        private readonly ApplicationDbContext _context;

        public AssignmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<AssignmentDto>> GetTeacherAssignmentsAsync(string teacherUserId, CancellationToken cancellationToken = default)
        {
            var teacher = await GetTeacherByUserIdAsync(teacherUserId, cancellationToken);

            return await _context.Assignments.AsNoTracking()
                .Where(x => x.TeacherId == teacher.Id && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapAssignmentDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AssignmentDto> GetTeacherAssignmentByIdAsync(string actorUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var isAdmin = await _context.SchoolAdmins.AsNoTracking()
                .AnyAsync(x => x.ApplicationUserId == actorUserId && x.IsActive, cancellationToken);
            var isSuperAdmin = await _context.Users.AsNoTracking()
                .AnyAsync(x => x.Id == actorUserId && x.IsSuperAdmin, cancellationToken);

            if (!isAdmin && !isSuperAdmin)
            {
                var canAccess = await ValidateTeacherAssignmentAccessAsync(actorUserId, assignmentId, cancellationToken);
                if (!canAccess) throw new ForbiddenException("You do not have access to this assignment.");
            }

            var assignment = await _context.Assignments.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);

            if (assignment == null) throw new NotFoundException("Assignment not found.");

            return MapAssignmentDto(assignment);
        }

        //=======================
        public async Task<AssignmentDto> CreateAssignmentAsync(string teacherUserId, AssignmentUpsertDto request, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);
            var teacher = await GetTeacherByUserIdAsync(teacherUserId, cancellationToken);

            var classExists = await _context.AcademicClasses.AsNoTracking()
                .AnyAsync(x => x.Id == request.AcademicClassId && x.SchoolId == teacher.SchoolId && x.IsActive, cancellationToken);
            if (!classExists) throw new NotFoundException("Academic class not found.");

            if (!string.IsNullOrWhiteSpace(request.SectionId))
            {
                var sectionExists = await _context.Sections.AsNoTracking()
                    .AnyAsync(x => x.Id == request.SectionId && x.SchoolId == teacher.SchoolId && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);
                if (!sectionExists) throw new NotFoundException("Section not found.");
            }

            var subjectExists = await _context.Subjects.AsNoTracking()
                .AnyAsync(x => x.Id == request.SubjectId && x.SchoolId == teacher.SchoolId && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);
            if (!subjectExists) throw new NotFoundException("Subject not found.");

            await ValidateDueDateAsync(request.SectionId, request.AcademicClassId, request.SubjectId, request.DueAt, teacher.SchoolId, request.AcademicYearId, cancellationToken);

            var assignment = new Assignment
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = teacher.SchoolId,
                AcademicYearId = request.AcademicYearId,
                AcademicClassId = request.AcademicClassId,
                SectionId = !string.IsNullOrWhiteSpace(request.SectionId) ? request.SectionId : null,
                SubjectId = request.SubjectId,
                TeacherId = teacher.Id,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                DueAt = request.DueAt,
                IsActive = request.IsActive,
                IsDeleted = false,
                CreatedByUserId = teacherUserId
            };

            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync(cancellationToken);

            await ReplaceAssignmentAttachmentsAsync(assignment.Id, request.FileIds, cancellationToken);

            return MapAssignmentDto(assignment);
        }

        //=======================
        public async Task<AssignmentDto> CreateAssignmentByAdminAsync(string adminUserId, AssignmentAdminCreateDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("School is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicYearId)) throw new ValidationException("Academic year is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicClassId)) throw new ValidationException("Academic class is required.");
            if (string.IsNullOrWhiteSpace(request.SubjectId)) throw new ValidationException("Subject is required.");
            if (string.IsNullOrWhiteSpace(request.Title)) throw new ValidationException("Title is required.");
            var classExists = await _context.AcademicClasses.AsNoTracking()
                .AnyAsync(x => x.Id == request.AcademicClassId && x.SchoolId == request.SchoolId && x.IsActive, cancellationToken);
            if (!classExists) throw new NotFoundException("Academic class not found.");

            if (!string.IsNullOrWhiteSpace(request.SectionId))
            {
                var sectionExists = await _context.Sections.AsNoTracking()
                    .AnyAsync(x => x.Id == request.SectionId && x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);
                if (!sectionExists) throw new NotFoundException("Section not found.");
            }

            var subjectExists = await _context.Subjects.AsNoTracking()
                .AnyAsync(x => x.Id == request.SubjectId && x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);
            if (!subjectExists) throw new NotFoundException("Subject not found.");

            await ValidateDueDateAsync(request.SectionId, request.AcademicClassId, request.SubjectId, request.DueAt, request.SchoolId, request.AcademicYearId, cancellationToken);

            var resolvedSectionId = request.SectionId;
            if (string.IsNullOrWhiteSpace(resolvedSectionId))
            {
                var defaultSection = await _context.Sections.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.AcademicClassId == request.AcademicClassId
                                           && x.SchoolId == request.SchoolId
                                           && x.AcademicYearId == request.AcademicYearId
                                           && x.IsDefault
                                           && x.IsActive, cancellationToken);
                if (defaultSection != null)
                    resolvedSectionId = defaultSection.Id;
            }

            var timetableEntry = await _context.WeeklyTimetableEntries.AsNoTracking()
                .FirstOrDefaultAsync(x => x.SectionId == resolvedSectionId
                                       && x.SubjectId == request.SubjectId
                                       && x.SchoolId == request.SchoolId
                                       && x.AcademicYearId == request.AcademicYearId
                                       && !x.IsDeleted, cancellationToken);
            if (timetableEntry == null)
                throw new NotFoundException("No teacher found for this subject in the timetable. Please ensure the subject is assigned to a teacher in the timetable.");

            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == timetableEntry.TeacherId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (teacher == null)
                throw new NotFoundException("The teacher assigned to this subject in the timetable is no longer active.");

            var assignment = new Assignment
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                AcademicClassId = request.AcademicClassId,
                SectionId = !string.IsNullOrWhiteSpace(request.SectionId) ? request.SectionId : null,
                SubjectId = request.SubjectId,
                TeacherId = timetableEntry.TeacherId,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                DueAt = request.DueAt,
                IsActive = request.IsActive,
                IsDeleted = false,
                CreatedByUserId = adminUserId
            };

            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync(cancellationToken);

            await ReplaceAssignmentAttachmentsAsync(assignment.Id, request.FileIds, cancellationToken);

            return MapAssignmentDto(assignment);
        }

        //=======================
        public async Task<AssignmentDto> UpdateAssignmentAsync(string actorUserId, string assignmentId, AssignmentUpsertDto request, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var isAdmin = await _context.SchoolAdmins.AsNoTracking()
                .AnyAsync(x => x.ApplicationUserId == actorUserId && x.IsActive, cancellationToken);
            var isSuperAdmin = await _context.Users.AsNoTracking()
                .AnyAsync(x => x.Id == actorUserId && x.IsSuperAdmin, cancellationToken);

            if (!isAdmin && !isSuperAdmin)
            {
                var canAccess = await ValidateTeacherAssignmentAccessAsync(actorUserId, assignmentId, cancellationToken);
                if (!canAccess) throw new ForbiddenException("You do not have access to update this assignment.");
            }

            var assignment = await _context.Assignments.FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) throw new NotFoundException("Assignment not found.");

            assignment.AcademicYearId = request.AcademicYearId;
            assignment.AcademicClassId = request.AcademicClassId;
            assignment.SectionId = !string.IsNullOrWhiteSpace(request.SectionId) ? request.SectionId : null;
            assignment.SubjectId = request.SubjectId;
            assignment.Title = request.Title.Trim();
            assignment.Description = request.Description?.Trim();
            assignment.DueAt = request.DueAt;
            assignment.IsActive = request.IsActive;
            assignment.UpdatedByUserId = actorUserId;
            assignment.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            await ReplaceAssignmentAttachmentsAsync(assignment.Id, request.FileIds, cancellationToken);

            return MapAssignmentDto(assignment);
        }

        //=======================
        public async Task DeleteAssignmentAsync(string actorUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var isAdmin = await _context.SchoolAdmins.AsNoTracking()
                .AnyAsync(x => x.ApplicationUserId == actorUserId && x.IsActive, cancellationToken);
            var isSuperAdmin = await _context.Users.AsNoTracking()
                .AnyAsync(x => x.Id == actorUserId && x.IsSuperAdmin, cancellationToken);

            if (!isAdmin && !isSuperAdmin)
            {
                var canAccess = await ValidateTeacherAssignmentAccessAsync(actorUserId, assignmentId, cancellationToken);
                if (!canAccess) throw new ForbiddenException("You do not have access to delete this assignment.");
            }

            var assignment = await _context.Assignments.FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) throw new NotFoundException("Assignment not found.");

            assignment.IsDeleted = true;
            assignment.DeletedAt = DateAndTime.NP;
            assignment.DeletedByUserId = actorUserId;
            assignment.IsActive = false;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<List<AssignmentDto>> GetStudentAssignmentsAsync(string studentUserId, CancellationToken cancellationToken = default)
        {
            var student = await GetStudentByUserIdAsync(studentUserId, cancellationToken);

            var sectionIds = await _context.Enrollment.AsNoTracking()
                .Where(x => x.StudentId == student.Id && x.Status == EnrollmentStatus.Active && x.SectionId != null)
                .Select(x => x.SectionId!)
                .Distinct()
                .ToListAsync(cancellationToken);

            return await _context.Assignments.AsNoTracking()
                .Where(x => x.SchoolId == student.SchoolId && !x.IsDeleted && sectionIds.Contains(x.SectionId))
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapAssignmentDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AssignmentDto> GetStudentAssignmentByIdAsync(string studentUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateStudentAssignmentAccessAsync(studentUserId, assignmentId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("You do not have access to this assignment.");

            var assignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) throw new NotFoundException("Assignment not found.");

            return MapAssignmentDto(assignment);
        }

        //=======================
        public async Task<List<AssignmentDto>> GetGuardianStudentAssignmentsAsync(string guardianUserId, string studentId, CancellationToken cancellationToken = default)
        {
            var hasAccess = await ValidateGuardianStudentLinkAsync(guardianUserId, studentId, cancellationToken);
            if (!hasAccess) throw new ForbiddenException("Guardian does not have access to this student.");

            var sectionIds = await _context.Enrollment.AsNoTracking()
                .Where(x => x.StudentId == studentId && x.Status == EnrollmentStatus.Active && x.SectionId != null)
                .Select(x => x.SectionId!)
                .Distinct()
                .ToListAsync(cancellationToken);

            var schoolId = await _context.Students.AsNoTracking().Where(x => x.Id == studentId).Select(x => x.SchoolId).FirstOrDefaultAsync(cancellationToken);

            return await _context.Assignments.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted && sectionIds.Contains(x.SectionId))
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapAssignmentDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AssignmentDto> GetGuardianStudentAssignmentByIdAsync(string guardianUserId, string studentId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateGuardianAssignmentAccessAsync(guardianUserId, studentId, assignmentId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("Guardian does not have access to this assignment.");

            var assignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) throw new NotFoundException("Assignment not found.");

            return MapAssignmentDto(assignment);
        }

        //=======================
        public async Task<List<AssignmentPracticalCalculationDto>> GetAssignmentsForPracticalCalculationAsync(string schoolId, string academicYearId, string sectionId, string subjectId, DateTime? dueBefore = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Assignments.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.SectionId == sectionId && x.SubjectId == subjectId && !x.IsDeleted);

            if (dueBefore.HasValue)
            {
                query = query.Where(x => x.DueAt <= dueBefore.Value);
            }

            return await query
                .OrderBy(x => x.DueAt)
                .Select(x => new AssignmentPracticalCalculationDto
                {
                    AssignmentId = x.Id,
                    DueAt = x.DueAt,
                    TotalSubmissions = x.AssignmentSubmissions.Count,
                    CheckedSubmissions = x.AssignmentSubmissions.Count(s => s.Status == Models.Enums.AssignmentSubmissionStatus.Checked)
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<StudentCanSubmitDto> CanStudentSubmitAsync(string studentUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateStudentAssignmentAccessAsync(studentUserId, assignmentId, cancellationToken);
            if (!canAccess)
            {
                return new StudentCanSubmitDto { CanSubmit = false, Reason = "Student cannot access this assignment." };
            }

            var assignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null)
            {
                return new StudentCanSubmitDto { CanSubmit = false, Reason = "Assignment not found." };
            }

            if (assignment.DueAt < DateAndTime.NP)
            {
                return new StudentCanSubmitDto { CanSubmit = false, Reason = "Assignment due date has passed." };
            }

            return new StudentCanSubmitDto { CanSubmit = true };
        }

        //=======================
        public async Task<bool> ValidateTeacherAssignmentAccessAsync(string teacherUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive && !x.IsDeleted, cancellationToken);

            if (teacher == null) return false;

            return await _context.Assignments.AsNoTracking()
                .AnyAsync(x => x.Id == assignmentId && x.TeacherId == teacher.Id && !x.IsDeleted, cancellationToken);
        }

        //=======================
        public async Task<bool> ValidateStudentAssignmentAccessAsync(string studentUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == studentUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (student == null) return false;

            var assignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) return false;
            if (assignment.SchoolId != student.SchoolId) return false;

            return await _context.Enrollment.AsNoTracking()
                .AnyAsync(x => x.StudentId == student.Id && x.Status == EnrollmentStatus.Active && x.SectionId == assignment.SectionId, cancellationToken);
        }

        //=======================
        public async Task<bool> ValidateGuardianAssignmentAccessAsync(string guardianUserId, string studentId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var linked = await ValidateGuardianStudentLinkAsync(guardianUserId, studentId, cancellationToken);
            if (!linked) return false;

            var assignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) return false;

            return await _context.Enrollment.AsNoTracking()
                .AnyAsync(x => x.StudentId == studentId && x.Status == EnrollmentStatus.Active && x.SectionId == assignment.SectionId, cancellationToken);
        }

        //=======================
        private async Task<Teacher> GetTeacherByUserIdAsync(string teacherUserId, CancellationToken cancellationToken)
        {
            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive && !x.IsDeleted, cancellationToken);

            if (teacher == null) throw new ForbiddenException("Teacher profile not found.");
            return teacher;
        }

        //=======================
        private async Task<Student> GetStudentByUserIdAsync(string studentUserId, CancellationToken cancellationToken)
        {
            var student = await _context.Students.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == studentUserId && x.IsActive && !x.IsDeleted, cancellationToken);

            if (student == null) throw new ForbiddenException("Student profile not found.");
            return student;
        }

        //=======================
        public async Task<List<AssignmentListItemDto>> GetAdminSchoolAssignmentsAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments.AsNoTracking()
                .Include(x => x.AcademicClass)
                .Include(x => x.Subject)
                .Include(x => x.Teacher).ThenInclude(t => t.ApplicationUser)
                .Include(x => x.Section)
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new AssignmentListItemDto
                {
                    AssignmentId = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    SubjectName = x.Subject != null ? x.Subject.Name : string.Empty,
                    TeacherName = x.Teacher != null && x.Teacher.ApplicationUser != null ? x.Teacher.ApplicationUser.FullName : string.Empty,
                    ClassName = x.AcademicClass != null ? x.AcademicClass.Name : string.Empty,
                    SectionName = x.Section != null ? x.Section.Name : null,
                    DueAt = x.DueAt,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    FileIds = x.AssignmentAttachments.Select(a => a.FileId).ToList()
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<List<AssignmentListItemDto>> GetAdminClassAssignmentsAsync(string schoolId, string academicYearId, string academicClassId, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments.AsNoTracking()
                .Include(x => x.AcademicClass)
                .Include(x => x.Subject)
                .Include(x => x.Teacher).ThenInclude(t => t.ApplicationUser)
                .Include(x => x.Section)
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.AcademicClassId == academicClassId
                         && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new AssignmentListItemDto
                {
                    AssignmentId = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    SubjectName = x.Subject != null ? x.Subject.Name : string.Empty,
                    TeacherName = x.Teacher != null && x.Teacher.ApplicationUser != null ? x.Teacher.ApplicationUser.FullName : string.Empty,
                    ClassName = x.AcademicClass != null ? x.AcademicClass.Name : string.Empty,
                    SectionName = x.Section != null ? x.Section.Name : null,
                    DueAt = x.DueAt,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    FileIds = x.AssignmentAttachments.Select(a => a.FileId).ToList()
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<List<AssignmentListItemDto>> GetAdminSectionAssignmentsAsync(string schoolId, string academicYearId, string sectionId, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments.AsNoTracking()
                .Include(x => x.AcademicClass)
                .Include(x => x.Subject)
                .Include(x => x.Teacher).ThenInclude(t => t.ApplicationUser)
                .Include(x => x.Section)
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.SectionId == sectionId
                         && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new AssignmentListItemDto
                {
                    AssignmentId = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    SubjectName = x.Subject != null ? x.Subject.Name : string.Empty,
                    TeacherName = x.Teacher != null && x.Teacher.ApplicationUser != null ? x.Teacher.ApplicationUser.FullName : string.Empty,
                    ClassName = x.AcademicClass != null ? x.AcademicClass.Name : string.Empty,
                    SectionName = x.Section != null ? x.Section.Name : null,
                    DueAt = x.DueAt,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    FileIds = x.AssignmentAttachments.Select(a => a.FileId).ToList()
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<List<AssignmentListItemDto>> GetAdminSubjectAssignmentsAsync(string schoolId, string academicYearId, string sectionId, string subjectId, CancellationToken cancellationToken = default)
        {
            return await _context.Assignments.AsNoTracking()
                .Include(x => x.AcademicClass)
                .Include(x => x.Subject)
                .Include(x => x.Teacher).ThenInclude(t => t.ApplicationUser)
                .Include(x => x.Section)
                .Where(x => x.SchoolId == schoolId
                         && x.AcademicYearId == academicYearId
                         && x.SectionId == sectionId
                         && x.SubjectId == subjectId
                         && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new AssignmentListItemDto
                {
                    AssignmentId = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    SubjectName = x.Subject != null ? x.Subject.Name : string.Empty,
                    TeacherName = x.Teacher != null && x.Teacher.ApplicationUser != null ? x.Teacher.ApplicationUser.FullName : string.Empty,
                    ClassName = x.AcademicClass != null ? x.AcademicClass.Name : string.Empty,
                    SectionName = x.Section != null ? x.Section.Name : null,
                    DueAt = x.DueAt,
                    IsActive = x.IsActive,
                    CreatedAt = x.CreatedAt,
                    FileIds = x.AssignmentAttachments.Select(a => a.FileId).ToList()
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        private Task<bool> ValidateGuardianStudentLinkAsync(string guardianUserId, string studentId, CancellationToken cancellationToken)
        {
            return _context.GuardianStudentLinks.AsNoTracking()
                .AnyAsync(x => x.StudentId == studentId && x.IsActive && x.Guardian != null && x.Guardian.ApplicationUserId == guardianUserId && x.Guardian.IsActive && !x.Guardian.IsDeleted, cancellationToken);
        }

        //=======================
        private static AssignmentDto MapAssignmentDto(Assignment x)
        {
            return new AssignmentDto
            {
                AssignmentId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                AcademicClassId = x.AcademicClassId,
                SectionId = x.SectionId,
                SubjectId = x.SubjectId,
                TeacherId = x.TeacherId,
                Title = x.Title,
                Description = x.Description,
                DueAt = x.DueAt,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            };
        }

        //=======================
        private async Task ReplaceAssignmentAttachmentsAsync(string assignmentId, List<string>? fileIds, CancellationToken cancellationToken)
        {
            var existing = await _context.AssignmentAttachments
                .Where(x => x.AssignmentId == assignmentId)
                .ToListAsync(cancellationToken);

            if (existing.Count > 0)
                _context.AssignmentAttachments.RemoveRange(existing);

            var normalized = fileIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList() ?? [];
            foreach (var fileId in normalized)
            {
                _context.AssignmentAttachments.Add(new AssignmentAttachment
                {
                    Id = Guid.NewGuid().ToString(),
                    AssignmentId = assignmentId,
                    FileId = fileId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        private async Task ValidateDueDateAsync(string? sectionId, string academicClassId, string subjectId, DateTime dueAt, string schoolId, string academicYearId, CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(DateAndTime.NP);
            var nowTime = TimeOnly.FromDateTime(DateAndTime.NP);

            var resolvedSectionId = sectionId;
            if (string.IsNullOrWhiteSpace(resolvedSectionId))
            {
                var defaultSection = await _context.Sections.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.AcademicClassId == academicClassId
                                           && x.SchoolId == schoolId
                                           && x.AcademicYearId == academicYearId
                                           && x.IsDefault
                                           && x.IsActive, cancellationToken);
                if (defaultSection != null)
                    resolvedSectionId = defaultSection.Id;
            }

            if (string.IsNullOrWhiteSpace(resolvedSectionId))
                return;

            TimeOnly? minEndTime = null;
            DateOnly minDate = today;

            for (int i = 0; i <= 7; i++)
            {
                var checkDate = today.AddDays(i);
                var weekday = (Weekday)((int)checkDate.DayOfWeek + 1);

                var entry = await _context.WeeklyTimetableEntries.AsNoTracking()
                    .Include(x => x.BellScheduleSlot)
                    .FirstOrDefaultAsync(x => x.SectionId == resolvedSectionId
                                           && x.SubjectId == subjectId
                                           && x.Weekday == weekday
                                           && x.SchoolId == schoolId
                                           && x.AcademicYearId == academicYearId
                                           && !x.IsDeleted, cancellationToken);

                if (entry?.BellScheduleSlot != null)
                {
                    if (i == 0 && entry.BellScheduleSlot.EndTime <= nowTime)
                        continue;

                    minEndTime = entry.BellScheduleSlot.EndTime;
                    minDate = checkDate;
                    break;
                }
            }

            if (minEndTime == null)
                return;

            var dueDateOnly = DateOnly.FromDateTime(dueAt);
            var dueTimeOnly = TimeOnly.FromDateTime(dueAt);

            if (dueDateOnly < minDate || (dueDateOnly == minDate && dueTimeOnly <= minEndTime.Value))
                throw new ValidationException($"Due date must be after the next scheduled period for this subject. The next period ends at {minDate:yyyy-MM-dd} {minEndTime}.");
        }

        private static void ValidateUpsertRequest(AssignmentUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.AcademicYearId)) throw new ValidationException("Academic year is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicClassId)) throw new ValidationException("Academic class is required.");
            if (string.IsNullOrWhiteSpace(request.SubjectId)) throw new ValidationException("Subject is required.");
            if (string.IsNullOrWhiteSpace(request.Title)) throw new ValidationException("Title is required.");
        }
    }
}
