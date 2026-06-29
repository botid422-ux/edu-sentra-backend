using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Exams.Models.Dtos;
using SchoolManagement.Modules.v1.Exams.Models.Entities;
using SchoolManagement.Modules.v1.Exams.Models.Enums;

namespace SchoolManagement.Modules.v1.Exams.Services
{
    public class ExamSectionService
    {
        private readonly ApplicationDbContext _context;

        public ExamSectionService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<ExamSectionDto>> GetByExamAsync(string examId, CancellationToken cancellationToken = default)
        {
            return await _context.ExamSections.AsNoTracking()
                .Where(x => x.ExamId == examId && !x.IsDeleted)
                .OrderBy(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<ExamSectionDto> GetByIdAsync(string examSectionId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamSections.AsNoTracking().FirstOrDefaultAsync(x => x.Id == examSectionId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam section not found.");
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamSectionDto> CreateAsync(ExamSectionUpsertDto request, CancellationToken cancellationToken = default)
        {
            var entity = new ExamSection
            {
                Id = Guid.NewGuid().ToString(),
                ExamId = request.ExamId,
                SectionId = request.SectionId,
                GradeScaleVersionId = request.GradeScaleVersionId,
                ResultStatus = ExamSectionResultStatus.Draft,
                IsFinalized = false,
                StudentDownloadOpen = false,
                GuardianDownloadOpen = false,
                IsDeleted = false
            };

            _context.ExamSections.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamSectionDto> UpdateAsync(string examSectionId, ExamSectionUpsertDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamSections.FirstOrDefaultAsync(x => x.Id == examSectionId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam section not found.");

            entity.SectionId = request.SectionId;
            entity.GradeScaleVersionId = request.GradeScaleVersionId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamSectionDto> FinalizeAsync(string examSectionId, string finalizedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamSections.FirstOrDefaultAsync(x => x.Id == examSectionId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam section not found.");

            entity.IsFinalized = true;
            entity.ResultStatus = ExamSectionResultStatus.Draft;
            entity.FinalizedByUserId = finalizedByUserId;
            entity.FinalizedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamSectionDto> PublishAsync(string examSectionId, string publishedByUserId, bool studentDownloadOpen, bool guardianDownloadOpen, CancellationToken cancellationToken = default)
        {
            var entity = await _context.ExamSections.FirstOrDefaultAsync(x => x.Id == examSectionId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam section not found.");

            entity.ResultStatus = ExamSectionResultStatus.Published;
            entity.PublishedByUserId = publishedByUserId;
            entity.PublishedAt = DateAndTime.NP;
            entity.StudentDownloadOpen = studentDownloadOpen;
            entity.GuardianDownloadOpen = guardianDownloadOpen;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        private static ExamSectionDto MapDto(ExamSection x)
        {
            return new ExamSectionDto
            {
                ExamSectionId = x.Id,
                ExamId = x.ExamId,
                SectionId = x.SectionId,
                GradeScaleVersionId = x.GradeScaleVersionId,
                ResultStatus = x.ResultStatus,
                IsFinalized = x.IsFinalized
            };
        }
    }
}
