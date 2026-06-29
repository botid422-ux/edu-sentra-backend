using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Teachers.Models.Dtos;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;

namespace SchoolManagement.Modules.v1.Teachers.Services
{
    public class TeacherAssignmentService
    {
        private readonly ApplicationDbContext _context;

        public TeacherAssignmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ClassTeacherAssignmentDto> AssignClassTeacherAsync(AssignClassTeacherDto request, CancellationToken cancellationToken = default)
        {
            var sectionExists = await _context.Sections.AsNoTracking()
                .AnyAsync(x => x.Id == request.SectionId && x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);
            if (!sectionExists) throw new NotFoundException("Section not found.");

            var teacherExists = await _context.Teachers.AsNoTracking()
                .AnyAsync(x => x.Id == request.TeacherId && x.SchoolId == request.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (!teacherExists) throw new NotFoundException("Teacher not found.");

            var existingForSection = await _context.ClassTeacherAssignments
                .Where(x => x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.SectionId == request.SectionId && x.IsActive)
                .ToListAsync(cancellationToken);

            foreach (var old in existingForSection)
            {
                old.IsActive = false;
                old.UpdatedByUserId = request.AssignedByUserId;
                old.UpdatedAt = DateAndTime.NP;
            }

            var entity = new ClassTeacherAssignment
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                SectionId = request.SectionId,
                TeacherId = request.TeacherId,
                AssignedByUserId = request.AssignedByUserId,
                AssignedAt = DateAndTime.NP,
                IsActive = true,
                CreatedByUserId = request.AssignedByUserId
            };

            _context.ClassTeacherAssignments.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return MapClassAssignment(entity);
        }

        public async Task<List<ClassTeacherAssignmentDto>> GetClassAssignmentsAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.ClassTeacherAssignments.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.IsActive)
                .OrderByDescending(x => x.AssignedAt)
                .Select(x => MapClassAssignment(x))
                .ToListAsync(cancellationToken);
        }

        public async Task RemoveClassAssignmentAsync(string classTeacherAssignmentId, string removedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ClassTeacherAssignments.FirstOrDefaultAsync(x => x.Id == classTeacherAssignmentId && x.IsActive, cancellationToken);
            if (entity == null) throw new NotFoundException("Class teacher assignment not found.");

            entity.IsActive = false;
            entity.UpdatedByUserId = removedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<TeacherSubjectAssignmentDto> AssignSubjectTeacherAsync(AssignSubjectTeacherDto request, CancellationToken cancellationToken = default)
        {
            var sectionExists = await _context.Sections.AsNoTracking()
                .AnyAsync(x => x.Id == request.SectionId && x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);
            if (!sectionExists) throw new NotFoundException("Section not found.");

            var subjectExists = await _context.Subjects.AsNoTracking()
                .AnyAsync(x => x.Id == request.SubjectId && x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.IsActive, cancellationToken);
            if (!subjectExists) throw new NotFoundException("Subject not found.");

            var teacherExists = await _context.Teachers.AsNoTracking()
                .AnyAsync(x => x.Id == request.TeacherId && x.SchoolId == request.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (!teacherExists) throw new NotFoundException("Teacher not found.");

            var existing = await _context.TeacherSubjectAssignments
                .Where(x => x.SchoolId == request.SchoolId && x.AcademicYearId == request.AcademicYearId && x.SectionId == request.SectionId && x.SubjectId == request.SubjectId && x.IsActive)
                .ToListAsync(cancellationToken);

            foreach (var old in existing)
            {
                old.IsActive = false;
                old.UpdatedByUserId = request.AssignedByUserId;
                old.UpdatedAt = DateAndTime.NP;
            }

            var entity = new TeacherSubjectAssignment
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                SectionId = request.SectionId,
                SubjectId = request.SubjectId,
                TeacherId = request.TeacherId,
                AssignedByUserId = request.AssignedByUserId,
                AssignedAt = DateAndTime.NP,
                IsActive = true,
                CreatedByUserId = request.AssignedByUserId
            };

            _context.TeacherSubjectAssignments.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return MapSubjectAssignment(entity);
        }

        public async Task<List<TeacherSubjectAssignmentDto>> GetSubjectAssignmentsAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.TeacherSubjectAssignments.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.IsActive)
                .OrderByDescending(x => x.AssignedAt)
                .Select(x => MapSubjectAssignment(x))
                .ToListAsync(cancellationToken);
        }

        public async Task RemoveSubjectAssignmentAsync(string teacherSubjectAssignmentId, string removedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.TeacherSubjectAssignments.FirstOrDefaultAsync(x => x.Id == teacherSubjectAssignmentId && x.IsActive, cancellationToken);
            if (entity == null) throw new NotFoundException("Teacher subject assignment not found.");

            entity.IsActive = false;
            entity.UpdatedByUserId = removedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> ValidateClassAssignmentOwnershipAsync(string schoolId, string classTeacherAssignmentId, CancellationToken cancellationToken = default)
        {
            return _context.ClassTeacherAssignments.AsNoTracking()
                .AnyAsync(x => x.Id == classTeacherAssignmentId && x.SchoolId == schoolId, cancellationToken);
        }

        public Task<bool> ValidateSubjectAssignmentOwnershipAsync(string schoolId, string teacherSubjectAssignmentId, CancellationToken cancellationToken = default)
        {
            return _context.TeacherSubjectAssignments.AsNoTracking()
                .AnyAsync(x => x.Id == teacherSubjectAssignmentId && x.SchoolId == schoolId, cancellationToken);
        }

        private static ClassTeacherAssignmentDto MapClassAssignment(ClassTeacherAssignment x)
        {
            return new ClassTeacherAssignmentDto
            {
                ClassTeacherAssignmentId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                SectionId = x.SectionId,
                TeacherId = x.TeacherId,
                IsActive = x.IsActive,
                AssignedByUserId = x.AssignedByUserId,
                AssignedAt = x.AssignedAt
            };
        }

        private static TeacherSubjectAssignmentDto MapSubjectAssignment(TeacherSubjectAssignment x)
        {
            return new TeacherSubjectAssignmentDto
            {
                TeacherSubjectAssignmentId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                SectionId = x.SectionId,
                SubjectId = x.SubjectId,
                TeacherId = x.TeacherId,
                IsActive = x.IsActive,
                AssignedByUserId = x.AssignedByUserId,
                AssignedAt = x.AssignedAt
            };
        }
    }
}
