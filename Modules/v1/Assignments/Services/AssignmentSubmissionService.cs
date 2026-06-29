using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Assignments.Models.Dtos;
using SchoolManagement.Modules.v1.Assignments.Models.Entities;
using SchoolManagement.Modules.v1.Assignments.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Assignments.Services
{
    public class AssignmentSubmissionService
    {
        private readonly ApplicationDbContext _context;

        public AssignmentSubmissionService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<AssignmentSubmissionDto> SubmitAssignmentAsync(string studentUserId, SubmitAssignmentDto request, CancellationToken cancellationToken = default)
        {
            ValidateSubmitRequest(request);

            var enrollment = await GetActiveStudentEnrollmentForAssignmentAsync(studentUserId, request.AssignmentId, cancellationToken);

            var existing = await _context.AssignmentSubmissions
                .FirstOrDefaultAsync(x => x.AssignmentId == request.AssignmentId && x.EnrollmentId == enrollment.Id, cancellationToken);

            if (existing != null)
            {
                throw new ConflictException("Submission already exists. Use update submission.");
            }

            var submission = new AssignmentSubmission
            {
                Id = Guid.NewGuid().ToString(),
                AssignmentId = request.AssignmentId,
                EnrollmentId = enrollment.Id,
                SubmissionType = request.SubmissionType,
                Status = AssignmentSubmissionStatus.Submitted,
                SubmittedAt = DateAndTime.NP,
                TeacherRemarks = request.Remarks
            };

            _context.AssignmentSubmissions.Add(submission);
            await _context.SaveChangesAsync(cancellationToken);

            await ReplaceAttachmentsAsync(submission.Id, request.FileIds, cancellationToken);

            return await GetSubmissionDtoByIdAsync(submission.Id, cancellationToken);
        }

        //=======================
        public async Task<AssignmentSubmissionDto> UpdateStudentSubmissionAsync(string studentUserId, string submissionId, UpdateStudentSubmissionDto request, CancellationToken cancellationToken = default)
        {
            if (!await ValidateSubmissionEditAllowedAsync(studentUserId, submissionId, cancellationToken))
            {
                throw new ForbiddenException("Submission cannot be edited.");
            }

            var submission = await _context.AssignmentSubmissions.FirstOrDefaultAsync(x => x.Id == submissionId, cancellationToken);
            if (submission == null) throw new NotFoundException("Submission not found.");

            submission.SubmissionType = request.SubmissionType;
            submission.TeacherRemarks = request.Remarks;
            submission.SubmittedAt = DateAndTime.NP;
            submission.Status = AssignmentSubmissionStatus.Submitted;

            await _context.SaveChangesAsync(cancellationToken);

            await ReplaceAttachmentsAsync(submission.Id, request.FileIds, cancellationToken);

            return await GetSubmissionDtoByIdAsync(submission.Id, cancellationToken);
        }

        //=======================
        public async Task<List<AssignmentSubmissionDto>> GetTeacherAssignmentSubmissionsAsync(string teacherUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateTeacherSubmissionAccessAsync(teacherUserId, assignmentId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("You do not have access to this assignment submissions.");

            return await _context.AssignmentSubmissions.AsNoTracking()
                .Where(x => x.AssignmentId == assignmentId)
                .OrderByDescending(x => x.SubmittedAt)
                .Select(x => MapSubmissionDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AssignmentSubmissionDto> GetTeacherAssignmentSubmissionByIdAsync(string teacherUserId, string submissionId, CancellationToken cancellationToken = default)
        {
            var submission = await _context.AssignmentSubmissions.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == submissionId, cancellationToken);
            if (submission == null) throw new NotFoundException("Submission not found.");

            var canAccess = await ValidateTeacherSubmissionAccessAsync(teacherUserId, submission.AssignmentId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("You do not have access to this submission.");

            return await GetSubmissionDtoByIdAsync(submissionId, cancellationToken);
        }

        //=======================
        public async Task<AssignmentSubmissionDto> MarkSubmissionCheckedAsync(string teacherUserId, string submissionId, MarkSubmissionCheckedDto request, CancellationToken cancellationToken = default)
        {
            var submission = await _context.AssignmentSubmissions
                .Include(x => x.Assignment)
                .FirstOrDefaultAsync(x => x.Id == submissionId, cancellationToken);
            if (submission == null) throw new NotFoundException("Submission not found.");

            var canAccess = await ValidateTeacherSubmissionAccessAsync(teacherUserId, submission.AssignmentId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("You do not have access to mark this submission.");

            submission.Status = AssignmentSubmissionStatus.Checked;
            submission.CheckedAt = DateAndTime.NP;
            submission.CheckedByUserId = teacherUserId;
            submission.TeacherRemarks = request.TeacherRemarks;

            await _context.SaveChangesAsync(cancellationToken);

            return await GetSubmissionDtoByIdAsync(submission.Id, cancellationToken);
        }

        //=======================
        public async Task<AssignmentSubmissionDto?> GetStudentSubmissionByAssignmentAsync(string studentUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == studentUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (student == null) throw new ForbiddenException("Student profile not found.");

            var submission = await _context.AssignmentSubmissions.AsNoTracking()
                .Where(x => x.AssignmentId == assignmentId && x.Enrollment != null && x.Enrollment.StudentId == student.Id)
                .OrderByDescending(x => x.SubmittedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (submission == null) return null;

            return await GetSubmissionDtoByIdAsync(submission.Id, cancellationToken);
        }

        //=======================
        public async Task<AssignmentCompletionSummaryDto> GetAssignmentCompletionSummaryAsync(string teacherUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var canAccess = await ValidateTeacherSubmissionAccessAsync(teacherUserId, assignmentId, cancellationToken);
            if (!canAccess) throw new ForbiddenException("You do not have access to this assignment.");

            var assignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) throw new NotFoundException("Assignment not found.");

            var totalStudents = await _context.Enrollment.AsNoTracking()
                .CountAsync(x => x.SchoolId == assignment.SchoolId && x.SectionId == assignment.SectionId && x.Status == EnrollmentStatus.Active, cancellationToken);

            var submitted = await _context.AssignmentSubmissions.AsNoTracking()
                .CountAsync(x => x.AssignmentId == assignmentId, cancellationToken);

            var checkedCount = await _context.AssignmentSubmissions.AsNoTracking()
                .CountAsync(x => x.AssignmentId == assignmentId && x.Status == AssignmentSubmissionStatus.Checked, cancellationToken);

            var rate = totalStudents == 0 ? 0m : Math.Round((decimal)submitted * 100m / totalStudents, 2);

            return new AssignmentCompletionSummaryDto
            {
                AssignmentId = assignmentId,
                TotalStudents = totalStudents,
                SubmittedCount = submitted,
                CheckedCount = checkedCount,
                CompletionRatePercent = rate
            };
        }

        //=======================
        public async Task<CompletionRateDto> GetStudentAssignmentCompletionRateAsync(string studentUserId, string academicYearId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == studentUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (student == null) throw new ForbiddenException("Student profile not found.");

            var sectionIds = await _context.Enrollment.AsNoTracking()
                .Where(x => x.StudentId == student.Id && x.AcademicYearId == academicYearId && x.Status == EnrollmentStatus.Active && x.SectionId != null)
                .Select(x => x.SectionId!)
                .Distinct()
                .ToListAsync(cancellationToken);

            var totalAssignments = await _context.Assignments.AsNoTracking()
                .CountAsync(x => x.SchoolId == student.SchoolId && x.AcademicYearId == academicYearId && sectionIds.Contains(x.SectionId) && !x.IsDeleted, cancellationToken);

            var submittedAssignments = await _context.AssignmentSubmissions.AsNoTracking()
                .Where(x => x.Enrollment != null && x.Enrollment.StudentId == student.Id && x.Assignment != null && x.Assignment.AcademicYearId == academicYearId)
                .Select(x => x.AssignmentId)
                .Distinct()
                .CountAsync(cancellationToken);

            var rate = totalAssignments == 0 ? 0m : Math.Round((decimal)submittedAssignments * 100m / totalAssignments, 2);
            return new CompletionRateDto { RatePercent = rate };
        }

        //=======================
        public async Task<CompletionRateDto> GetSubjectAssignmentCompletionRateBeforeExamAsync(string teacherUserId, string sectionId, string subjectId, DateTime examDate, CancellationToken cancellationToken = default)
        {
            var isAdmin = await _context.SchoolAdmins.AsNoTracking()
                .AnyAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive, cancellationToken);
            var isSuperAdmin = await _context.Users.AsNoTracking()
                .AnyAsync(x => x.Id == teacherUserId && x.IsSuperAdmin, cancellationToken);

            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (!isAdmin && !isSuperAdmin && teacher == null)
                throw new ForbiddenException("Teacher profile not found.");

            var assignmentQuery = _context.Assignments.AsNoTracking()
                .Where(x => x.SectionId == sectionId && x.SubjectId == subjectId && x.DueAt <= examDate && !x.IsDeleted);

            if (!isAdmin && !isSuperAdmin && teacher != null)
                assignmentQuery = assignmentQuery.Where(x => x.TeacherId == teacher.Id);

            var totalAssignments = await assignmentQuery.CountAsync(cancellationToken);

            var completedAssignments = await assignmentQuery
                .CountAsync(x => x.AssignmentSubmissions.Any(s => s.Status == AssignmentSubmissionStatus.Checked), cancellationToken);

            var rate = totalAssignments == 0 ? 0m : Math.Round((decimal)completedAssignments * 100m / totalAssignments, 2);
            return new CompletionRateDto { RatePercent = rate };
        }

        //=======================
        public async Task<bool> ValidateSubmissionEditAllowedAsync(string studentUserId, string submissionId, CancellationToken cancellationToken = default)
        {
            var submission = await _context.AssignmentSubmissions.AsNoTracking()
                .Include(x => x.Assignment)
                .Include(x => x.Enrollment)
                .ThenInclude(e => e!.Student)
                .FirstOrDefaultAsync(x => x.Id == submissionId, cancellationToken);

            if (submission == null || submission.Assignment == null || submission.Enrollment == null || submission.Enrollment.Student == null)
                return false;

            if (submission.Enrollment.Student.ApplicationUserId != studentUserId) return false;
            if (submission.Status == AssignmentSubmissionStatus.Checked) return false;
            if (submission.Assignment.DueAt < DateAndTime.NP) return false;

            return true;
        }

        //=======================
        public async Task<bool> ValidateTeacherSubmissionAccessAsync(string teacherUserId, string assignmentId, CancellationToken cancellationToken = default)
        {
            var isAdmin = await _context.SchoolAdmins.AsNoTracking()
                .AnyAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive, cancellationToken);
            var isSuperAdmin = await _context.Users.AsNoTracking()
                .AnyAsync(x => x.Id == teacherUserId && x.IsSuperAdmin, cancellationToken);

            if (isAdmin || isSuperAdmin)
                return true;

            var teacher = await _context.Teachers.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == teacherUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (teacher == null) return false;

            return await _context.Assignments.AsNoTracking()
                .AnyAsync(x => x.Id == assignmentId && x.TeacherId == teacher.Id && !x.IsDeleted, cancellationToken);
        }

        //=======================
        private async Task<Enrollment> GetActiveStudentEnrollmentForAssignmentAsync(string studentUserId, string assignmentId, CancellationToken cancellationToken)
        {
            var student = await _context.Students.AsNoTracking()
                .FirstOrDefaultAsync(x => x.ApplicationUserId == studentUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (student == null) throw new ForbiddenException("Student profile not found.");

            var assignment = await _context.Assignments.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == assignmentId && !x.IsDeleted, cancellationToken);
            if (assignment == null) throw new NotFoundException("Assignment not found.");

            var enrollment = await _context.Enrollment.AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.StudentId == student.Id &&
                    x.SchoolId == assignment.SchoolId &&
                    x.AcademicYearId == assignment.AcademicYearId &&
                    x.SectionId == assignment.SectionId &&
                    x.Status == EnrollmentStatus.Active,
                    cancellationToken);

            if (enrollment == null) throw new ForbiddenException("Student is not enrolled in the assignment section.");
            return enrollment;
        }

        //=======================
        private async Task ReplaceAttachmentsAsync(string submissionId, IEnumerable<string>? fileIds, CancellationToken cancellationToken)
        {
            var existing = await _context.AssignmentSubmissionAttachments
                .Where(x => x.AssignmentSubmissionId == submissionId)
                .ToListAsync(cancellationToken);

            if (existing.Count > 0)
            {
                _context.AssignmentSubmissionAttachments.RemoveRange(existing);
            }

            var normalized = fileIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList() ?? [];
            foreach (var fileId in normalized)
            {
                _context.AssignmentSubmissionAttachments.Add(new AssignmentSubmissionAttachment
                {
                    Id = Guid.NewGuid().ToString(),
                    AssignmentSubmissionId = submissionId,
                    FileId = fileId
                });
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        private static AssignmentSubmissionDto MapSubmissionDto(AssignmentSubmission x)
        {
            return new AssignmentSubmissionDto
            {
                SubmissionId = x.Id,
                AssignmentId = x.AssignmentId,
                EnrollmentId = x.EnrollmentId,
                StudentId = x.Enrollment != null ? x.Enrollment.StudentId : string.Empty,
                StudentName = x.Enrollment != null && x.Enrollment.Student != null && x.Enrollment.Student.ApplicationUser != null
                    ? x.Enrollment.Student.ApplicationUser.FullName
                    : string.Empty,
                SubmissionType = x.SubmissionType,
                Status = x.Status,
                SubmittedAt = x.SubmittedAt,
                CheckedAt = x.CheckedAt,
                CheckedByUserId = x.CheckedByUserId,
                TeacherRemarks = x.TeacherRemarks,
                Attachments = x.AssignmentSubmissionAttachments.Select(a => new AssignmentSubmissionAttachmentDto
                {
                    AttachmentId = a.Id,
                    FileId = a.FileId
                }).ToList()
            };
        }

        //=======================
        private async Task<AssignmentSubmissionDto> GetSubmissionDtoByIdAsync(string submissionId, CancellationToken cancellationToken)
        {
            var entity = await _context.AssignmentSubmissions.AsNoTracking()
                .Include(x => x.Enrollment)
                    .ThenInclude(e => e!.Student)
                        .ThenInclude(s => s!.ApplicationUser)
                .Include(x => x.AssignmentSubmissionAttachments)
                .FirstOrDefaultAsync(x => x.Id == submissionId, cancellationToken);

            if (entity == null) throw new NotFoundException("Submission not found.");
            return MapSubmissionDto(entity);
        }

        //=======================
        private static void ValidateSubmitRequest(SubmitAssignmentDto request)
        {
            if (string.IsNullOrWhiteSpace(request.AssignmentId)) throw new ValidationException("Assignment id is required.");
            if (request.SubmissionType == AssignmentSubmissionType.OnlineUpload && (request.FileIds == null || request.FileIds.Count == 0))
            {
                throw new ValidationException("At least one file is required for online submission.");
            }
        }
    }
}
