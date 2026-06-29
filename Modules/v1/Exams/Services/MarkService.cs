using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Exams.Models.Dtos;
using SchoolManagement.Modules.v1.Exams.Models.Entities;
using SchoolManagement.Modules.v1.Exams.Models.Enums;

namespace SchoolManagement.Modules.v1.Exams.Services
{
    public class MarkService
    {
        private readonly ApplicationDbContext _context;

        public MarkService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<StudentExamMarkDto>> GetByExamPaperAsync(string examPaperId, CancellationToken cancellationToken = default)
        {
            return await _context.StudentExamMarks.AsNoTracking()
                .Where(x => x.ExamPaperId == examPaperId)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<StudentExamMarkDto> UpsertMarkAsync(StudentMarkUpsertDto request, CancellationToken cancellationToken = default)
        {
            var paper = await _context.ExamsPapers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.ExamPaperId && !x.IsDeleted, cancellationToken);
            if (paper == null) throw new NotFoundException("Exam paper not found.");

            var mark = await _context.StudentExamMarks
                .FirstOrDefaultAsync(x => x.ExamPaperId == request.ExamPaperId && x.EnrollmentId == request.EnrollmentId, cancellationToken);

            if (mark == null)
            {
                mark = new StudentExamMark
                {
                    Id = Guid.NewGuid().ToString(),
                    ExamPaperId = request.ExamPaperId,
                    EnrollmentId = request.EnrollmentId,
                    MarkEntryStatus = ExamMarkEntryStatus.Pending
                };
                _context.StudentExamMarks.Add(mark);
            }

            mark.TheoryMarks = request.TheoryMarks;
            mark.ManualPracticalMarks = request.ManualPracticalMarks;
            mark.AssignmentPracticalMarks = request.AssignmentPracticalMarks;
            mark.TotalObtainedMarks = (request.TheoryMarks ?? 0m) + (request.ManualPracticalMarks ?? 0m) + (request.AssignmentPracticalMarks ?? 0m);
            mark.MarkEntryStatus = ExamMarkEntryStatus.Entered;
            mark.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(mark);
        }

        //=======================
        public async Task<List<StudentExamMarkDto>> BulkUpsertMarksAsync(List<StudentMarkUpsertDto> requests, CancellationToken cancellationToken = default)
        {
            var result = new List<StudentExamMarkDto>();
            foreach (var request in requests)
            {
                result.Add(await UpsertMarkAsync(request, cancellationToken));
            }
            return result;
        }

        //=======================
        private static StudentExamMarkDto MapDto(StudentExamMark x)
        {
            return new StudentExamMarkDto
            {
                StudentExamMarkId = x.Id,
                ExamPaperId = x.ExamPaperId,
                EnrollmentId = x.EnrollmentId,
                MarkEntryStatus = x.MarkEntryStatus,
                TheoryMarks = x.TheoryMarks,
                ManualPracticalMarks = x.ManualPracticalMarks,
                AssignmentPracticalMarks = x.AssignmentPracticalMarks,
                TotalObtainedMarks = x.TotalObtainedMarks
            };
        }
    }
}
