using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Exams.Models.Dtos;
using SchoolManagement.Modules.v1.Exams.Models.Entities;

namespace SchoolManagement.Modules.v1.Exams.Services
{
    public class ExamService
    {
        private readonly ApplicationDbContext _context;

        public ExamService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<ExamDto>> GetAllAsync(string schoolId, string academicYearId, CancellationToken cancellationToken = default)
        {
            return await _context.Exams.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.AcademicYearId == academicYearId && !x.IsDeleted)
                .OrderByDescending(x => x.StartDate)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<ExamDto> GetByIdAsync(string examId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Exams.AsNoTracking().FirstOrDefaultAsync(x => x.Id == examId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam not found.");
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamDto> CreateAsync(ExamUpsertDto request, CancellationToken cancellationToken = default)
        {
            var entity = new Exam
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                AcademicYearId = request.AcademicYearId,
                Name = request.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Description = request.Description,
                CreatedByUserId = request.CreatedByUserId,
                CreatedByUser = null,
                IsDeleted = false
            };

            _context.Exams.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task<ExamDto> UpdateAsync(string examId, ExamUpsertDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Exams.FirstOrDefaultAsync(x => x.Id == examId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam not found.");

            entity.Name = request.Name;
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
            entity.Description = request.Description;
            entity.UpdatedByUserId = request.CreatedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return MapDto(entity);
        }

        //=======================
        public async Task DeleteAsync(string examId, string deletedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Exams.FirstOrDefaultAsync(x => x.Id == examId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Exam not found.");

            entity.IsDeleted = true;
            entity.DeletedByUserId = deletedByUserId;
            entity.DeletedAt = DateAndTime.NP;
            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        private static ExamDto MapDto(Exam x)
        {
            return new ExamDto
            {
                ExamId = x.Id,
                SchoolId = x.SchoolId,
                AcademicYearId = x.AcademicYearId,
                Name = x.Name,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Description = x.Description,
                CreatedByUserId = x.CreatedByUserId
            };
        }
    }
}
