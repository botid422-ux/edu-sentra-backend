using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Exams.Models.Dtos;
using SchoolManagement.Modules.v1.Exams.Models.Entities;
using SchoolManagement.Modules.v1.Exams.Models.Enums;

namespace SchoolManagement.Modules.v1.Exams.Services
{
    public class ExamPaperService
    {
        private readonly ApplicationDbContext _context;

        public ExamPaperService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<ExamPaperDto>> GetByExamSectionAsync(string examSectionId, CancellationToken cancellationToken = default)
        {
            return await _context.ExamsPapers.AsNoTracking()
                .Where(x => x.ExamSectionId == examSectionId && !x.IsDeleted)
                .OrderBy(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<ExamPaperDto> GetByIdAsync(string examPaperId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamsPapers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == examPaperId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam paper not found.");
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamPaperDto> CreateAsync(ExamPaperUpsertDto request, CancellationToken cancellationToken = default)
        {
            var entity = new ExamPaper
            {
                Id = Guid.NewGuid().ToString(),
                ExamSectionId = request.ExamSectionId,
                SubjectId = request.SubjectId,
                MaxMarks = request.MaxMarks,
                PassMarks = request.PassMarks,
                HasPractical = request.HasPractical,
                PracticalMaxMarks = request.PracticalMaxMarks,
                AssignmentContributionPercent = request.AssignmentContributionPercent,
                WorkflowStatus = ExamPaperWorkflowStatus.Draft,
                IsDeleted = false
            };

            _context.ExamsPapers.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamPaperDto> UpdateAsync(string examPaperId, ExamPaperUpsertDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamsPapers.FirstOrDefaultAsync(x => x.Id == examPaperId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam paper not found.");

            entity.SubjectId = request.SubjectId;
            entity.MaxMarks = request.MaxMarks;
            entity.PassMarks = request.PassMarks;
            entity.HasPractical = request.HasPractical;
            entity.PracticalMaxMarks = request.PracticalMaxMarks;
            entity.AssignmentContributionPercent = request.AssignmentContributionPercent;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamPaperDto> ReVerifyAsync(string examPaperId, string reVerifiedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamsPapers.FirstOrDefaultAsync(x => x.Id == examPaperId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam paper not found.");

            entity.WorkflowStatus = ExamPaperWorkflowStatus.ReVerified;
            entity.ReVerifiedByUserId = reVerifiedByUserId;
            entity.ReVerifiedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamPaperDto> FinalizeAsync(string examPaperId, string finalizedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamsPapers.FirstOrDefaultAsync(x => x.Id == examPaperId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam paper not found.");

            entity.WorkflowStatus = ExamPaperWorkflowStatus.Finalized;
            entity.FinalizedByUserId = finalizedByUserId;
            entity.FinalizedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        private static ExamPaperDto MapDto(ExamPaper x)
        {
            return new ExamPaperDto
            {
                ExamPaperId = x.Id,
                ExamSectionId = x.ExamSectionId,
                SubjectId = x.SubjectId,
                MaxMarks = x.MaxMarks,
                PassMarks = x.PassMarks,
                HasPractical = x.HasPractical,
                PracticalMaxMarks = x.PracticalMaxMarks,
                AssignmentContributionPercent = x.AssignmentContributionPercent,
                WorkflowStatus = x.WorkflowStatus
            };
        }
    }
}
