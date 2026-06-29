using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Library.Models.Dtos;
using SchoolManagement.Modules.v1.Library.Models.Entities;
using SchoolManagement.Modules.v1.Library.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Library.Services
{
    public class BookService
    {
        private readonly ApplicationDbContext _context;

        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookDto>> GetBySchoolAsync(string schoolId, bool onlyActive = false, CancellationToken cancellationToken = default)
        {
            var query = _context.Books.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted);

            if (onlyActive)
            {
                query = query.Where(x => x.IsActive);
            }

            return await query
                .OrderBy(x => x.Title)
                .Select(x => new BookDto
                {
                    BookId = x.Id,
                    SchoolId = x.SchoolId,
                    Title = x.Title,
                    Author = x.Author,
                    Publisher = x.Publisher,
                    Isbn = x.Isbn,
                    Quantity = x.Quantity,
                    ShelfCode = x.ShelfCode,
                    IsActive = x.IsActive,
                    ActiveIssuedCount = x.BookIssues.Count(i => i.Status == BookIssueStatus.Issued),
                    AvailableCount = x.Quantity - x.BookIssues.Count(i => i.Status == BookIssueStatus.Issued)
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<BookDto> GetByIdAsync(string bookId, CancellationToken cancellationToken = default)
        {
            var book = await _context.Books.AsNoTracking()
                .Where(x => x.Id == bookId && !x.IsDeleted)
                .Select(x => new BookDto
                {
                    BookId = x.Id,
                    SchoolId = x.SchoolId,
                    Title = x.Title,
                    Author = x.Author,
                    Publisher = x.Publisher,
                    Isbn = x.Isbn,
                    Quantity = x.Quantity,
                    ShelfCode = x.ShelfCode,
                    IsActive = x.IsActive,
                    ActiveIssuedCount = x.BookIssues.Count(i => i.Status == BookIssueStatus.Issued),
                    AvailableCount = x.Quantity - x.BookIssues.Count(i => i.Status == BookIssueStatus.Issued)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (book == null) throw new NotFoundException("Book not found.");
            return book;
        }

        public async Task<BookDto> CreateAsync(BookUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = new Book
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                Title = request.Title.Trim(),
                Author = request.Author?.Trim(),
                Publisher = request.Publisher?.Trim(),
                Isbn = request.Isbn?.Trim(),
                Quantity = request.Quantity,
                ShelfCode = request.ShelfCode?.Trim(),
                IsActive = request.IsActive,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.Books.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<BookDto> UpdateAsync(string bookId, BookUpsertDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            ValidateUpsertRequest(request);

            var entity = await _context.Books.FirstOrDefaultAsync(x => x.Id == bookId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Book not found.");

            var activeIssuedCount = await _context.BookIssues.AsNoTracking()
                .CountAsync(x => x.BookId == entity.Id && x.Status == BookIssueStatus.Issued, cancellationToken);

            if (request.Quantity < activeIssuedCount)
                throw new ValidationException("Quantity cannot be less than currently issued copies.");

            entity.Title = request.Title.Trim();
            entity.Author = request.Author?.Trim();
            entity.Publisher = request.Publisher?.Trim();
            entity.Isbn = request.Isbn?.Trim();
            entity.Quantity = request.Quantity;
            entity.ShelfCode = request.ShelfCode?.Trim();
            entity.IsActive = request.IsActive;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<BookDto> AdjustQuantityAsync(string bookId, BookQuantityAdjustDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Books.FirstOrDefaultAsync(x => x.Id == bookId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Book not found.");

            var activeIssuedCount = await _context.BookIssues.AsNoTracking()
                .CountAsync(x => x.BookId == entity.Id && x.Status == BookIssueStatus.Issued, cancellationToken);

            if (request.Quantity < activeIssuedCount)
                throw new ValidationException("Quantity cannot be less than currently issued copies.");

            entity.Quantity = request.Quantity;
            entity.UpdatedByUserId = actorUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task DeleteAsync(string bookId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Books.FirstOrDefaultAsync(x => x.Id == bookId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Book not found.");

            var activeIssuedExists = await _context.BookIssues.AsNoTracking()
                .AnyAsync(x => x.BookId == entity.Id && x.Status == BookIssueStatus.Issued, cancellationToken);

            if (activeIssuedExists)
                throw new ConflictException("Cannot delete book while it has active issues.");

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.DeletedByUserId = actorUserId;
            entity.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> ValidateBookOwnershipAsync(string schoolId, string bookId, CancellationToken cancellationToken = default)
        {
            return _context.Books.AsNoTracking()
                .AnyAsync(x => x.Id == bookId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }

        private static void ValidateUpsertRequest(BookUpsertDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.Title)) throw new ValidationException("Title is required.");
            if (request.Quantity < 0) throw new ValidationException("Quantity cannot be negative.");
        }
    }
}
