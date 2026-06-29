using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Exams.Models.Dtos;

namespace SchoolManagement.Modules.v1.Exams.Services
{
    public class ResultService
    {
        private readonly ApplicationDbContext _context;

        public ResultService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<StudentExamResultDto> GetStudentResultAsync(string examSectionId, string enrollmentId, CancellationToken cancellationToken = default)
        {
            var marks = await _context.StudentExamMarks.AsNoTracking()
                .Where(x => x.EnrollmentId == enrollmentId && x.ExamPaper != null && x.ExamPaper.ExamSectionId == examSectionId)
                .Select(x => new
                {
                    x.ExamPaperId,
                    x.ExamPaper!.SubjectId,
                    x.TotalObtainedMarks,
                    x.ExamPaper.PassMarks,
                    x.ExamPaper.MaxMarks
                })
                .ToListAsync(cancellationToken);

            if (marks.Count == 0) throw new NotFoundException("Result not found.");

            var totalObtained = marks.Sum(x => x.TotalObtainedMarks ?? 0m);
            var totalMax = marks.Sum(x => x.MaxMarks);
            var percentage = totalMax == 0 ? 0m : Math.Round(totalObtained * 100m / totalMax, 2);

            return new StudentExamResultDto
            {
                ExamSectionId = examSectionId,
                EnrollmentId = enrollmentId,
                StudentId = await _context.Enrollment.AsNoTracking().Where(x => x.Id == enrollmentId).Select(x => x.StudentId).FirstOrDefaultAsync(cancellationToken) ?? string.Empty,
                TotalObtainedMarks = totalObtained,
                TotalMaxMarks = totalMax,
                Percentage = percentage,
                Subjects = marks.Select(x => new StudentSubjectResultDto
                {
                    ExamPaperId = x.ExamPaperId,
                    SubjectId = x.SubjectId,
                    TotalObtainedMarks = x.TotalObtainedMarks,
                    PassMarks = x.PassMarks,
                    IsPassed = (x.TotalObtainedMarks ?? 0m) >= x.PassMarks
                }).ToList()
            };
        }

        //=======================
        public async Task<List<StudentExamResultDto>> GetSectionResultsAsync(string examSectionId, CancellationToken cancellationToken = default)
        {
            var enrollmentIds = await _context.StudentExamMarks.AsNoTracking()
                .Where(x => x.ExamPaper != null && x.ExamPaper.ExamSectionId == examSectionId)
                .Select(x => x.EnrollmentId)
                .Distinct()
                .ToListAsync(cancellationToken);

            var results = new List<StudentExamResultDto>();
            foreach (var enrollmentId in enrollmentIds)
            {
                results.Add(await GetStudentResultAsync(examSectionId, enrollmentId, cancellationToken));
            }

            return results;
        }

        //=======================
        public async Task<List<StudentExamResultDto>> CalculateAndSaveSectionResultsAsync(string examSectionId, CancellationToken cancellationToken = default)
        {
            return await GetSectionResultsAsync(examSectionId, cancellationToken);
        }
    }
}
