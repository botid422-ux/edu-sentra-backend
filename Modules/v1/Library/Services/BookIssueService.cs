using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Library.Models.Dtos;
using SchoolManagement.Modules.v1.Library.Models.Entities;
using SchoolManagement.Modules.v1.Library.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Modules.v1.Library.Services
{
    public class BookIssueService
    {
        private readonly ApplicationDbContext _context;

        public BookIssueService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BookIssueDto> IssueBookAsync(IssueBookDto request, CancellationToken cancellationToken = default)
        {
            ValidateIssueRequest(request);

            var canBorrow = await CanBorrowAsync(request, cancellationToken);
            if (!canBorrow) throw new ConflictException("Borrow limit reached or no available copies.");

            var entity = new BookIssue
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                BookId = request.BookId,
                BorrowerUserId = request.BorrowerUserId,
                BorrowerRoleType = request.BorrowerRoleType,
                StudentId = request.StudentId,
                TeacherId = request.TeacherId,
                IssuedByUserId = request.IssuedByUserId,
                IssuedAt = DateAndTime.NP,
                DueDate = request.DueDate,
                Status = BookIssueStatus.Issued,
                CreatedByUserId = request.IssuedByUserId
            };

            _context.BookIssues.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<BookIssueDto> ReturnBookAsync(string bookIssueId, ReturnBookDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.BookIssues.FirstOrDefaultAsync(x => x.Id == bookIssueId, cancellationToken);
            if (entity == null) throw new NotFoundException("Book issue not found.");
            if (entity.Status == BookIssueStatus.Returned) throw new ConflictException("Book is already returned.");

            entity.Status = BookIssueStatus.Returned;
            entity.ReturnedAt = DateAndTime.NP;
            entity.ReturnedByUserId = request.ReturnedByUserId;
            entity.UpdatedByUserId = request.ReturnedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<BookRenewalDto> RenewBookAsync(string bookIssueId, RenewBookDto request, CancellationToken cancellationToken = default)
        {
            var issue = await _context.BookIssues.FirstOrDefaultAsync(x => x.Id == bookIssueId, cancellationToken);
            if (issue == null) throw new NotFoundException("Book issue not found.");
            if (issue.Status != BookIssueStatus.Issued) throw new ConflictException("Only active issued books can be renewed.");
            if (request.NewDueDate <= issue.DueDate) throw new ValidationException("New due date must be after current due date.");

            var renewal = new BookRenewal
            {
                Id = Guid.NewGuid().ToString(),
                BookIssueId = issue.Id,
                RenewedByUserId = request.RenewedByUserId,
                RenewedAt = DateAndTime.NP,
                PreviousDueDate = issue.DueDate,
                NewDueDate = request.NewDueDate,
                CreatedByUserId = request.RenewedByUserId
            };

            _context.BookRenewals.Add(renewal);

            issue.DueDate = request.NewDueDate;
            issue.UpdatedByUserId = request.RenewedByUserId;
            issue.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return new BookRenewalDto
            {
                BookRenewalId = renewal.Id,
                BookIssueId = renewal.BookIssueId,
                RenewedByUserId = renewal.RenewedByUserId,
                RenewedAt = renewal.RenewedAt,
                PreviousDueDate = renewal.PreviousDueDate,
                NewDueDate = renewal.NewDueDate
            };
        }

        public async Task<BookIssueDto> GetByIdAsync(string bookIssueId, CancellationToken cancellationToken = default)
        {
            var issue = await _context.BookIssues.AsNoTracking()
                .Where(x => x.Id == bookIssueId)
                .Select(x => new BookIssueDto
                {
                    BookIssueId = x.Id,
                    SchoolId = x.SchoolId,
                    BookId = x.BookId,
                    BookTitle = x.Book != null ? x.Book.Title : string.Empty,
                    BorrowerUserId = x.BorrowerUserId,
                    BorrowerName = x.BorrowerUser != null ? x.BorrowerUser.FullName : string.Empty,
                    BorrowerRoleType = x.BorrowerRoleType,
                    StudentId = x.StudentId,
                    TeacherId = x.TeacherId,
                    IssuedByUserId = x.IssuedByUserId,
                    IssuedAt = x.IssuedAt,
                    DueDate = x.DueDate,
                    ReturnedAt = x.ReturnedAt,
                    ReturnedByUserId = x.ReturnedByUserId,
                    Status = x.Status
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (issue == null) throw new NotFoundException("Book issue not found.");
            return issue;
        }

        public async Task<List<BookIssueDto>> GetActiveIssuesBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.BookIssues.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.Status == BookIssueStatus.Issued)
                .OrderByDescending(x => x.IssuedAt)
                .Select(x => new BookIssueDto
                {
                    BookIssueId = x.Id,
                    SchoolId = x.SchoolId,
                    BookId = x.BookId,
                    BookTitle = x.Book != null ? x.Book.Title : string.Empty,
                    BorrowerUserId = x.BorrowerUserId,
                    BorrowerName = x.BorrowerUser != null ? x.BorrowerUser.FullName : string.Empty,
                    BorrowerRoleType = x.BorrowerRoleType,
                    StudentId = x.StudentId,
                    TeacherId = x.TeacherId,
                    IssuedByUserId = x.IssuedByUserId,
                    IssuedAt = x.IssuedAt,
                    DueDate = x.DueDate,
                    ReturnedAt = x.ReturnedAt,
                    ReturnedByUserId = x.ReturnedByUserId,
                    Status = x.Status
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<BookIssueDto>> GetIssuesByBorrowerAsync(string borrowerUserId, CancellationToken cancellationToken = default)
        {
            return await _context.BookIssues.AsNoTracking()
                .Where(x => x.BorrowerUserId == borrowerUserId)
                .OrderByDescending(x => x.IssuedAt)
                .Select(x => new BookIssueDto
                {
                    BookIssueId = x.Id,
                    SchoolId = x.SchoolId,
                    BookId = x.BookId,
                    BookTitle = x.Book != null ? x.Book.Title : string.Empty,
                    BorrowerUserId = x.BorrowerUserId,
                    BorrowerName = x.BorrowerUser != null ? x.BorrowerUser.FullName : string.Empty,
                    BorrowerRoleType = x.BorrowerRoleType,
                    StudentId = x.StudentId,
                    TeacherId = x.TeacherId,
                    IssuedByUserId = x.IssuedByUserId,
                    IssuedAt = x.IssuedAt,
                    DueDate = x.DueDate,
                    ReturnedAt = x.ReturnedAt,
                    ReturnedByUserId = x.ReturnedByUserId,
                    Status = x.Status
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<BookIssueDto>> GetOverdueIssuesAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            var today = DateOnly.FromDateTime(DateAndTime.NP);

            return await _context.BookIssues.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.Status == BookIssueStatus.Issued && x.DueDate < today)
                .OrderBy(x => x.DueDate)
                .Select(x => new BookIssueDto
                {
                    BookIssueId = x.Id,
                    SchoolId = x.SchoolId,
                    BookId = x.BookId,
                    BookTitle = x.Book != null ? x.Book.Title : string.Empty,
                    BorrowerUserId = x.BorrowerUserId,
                    BorrowerName = x.BorrowerUser != null ? x.BorrowerUser.FullName : string.Empty,
                    BorrowerRoleType = x.BorrowerRoleType,
                    StudentId = x.StudentId,
                    TeacherId = x.TeacherId,
                    IssuedByUserId = x.IssuedByUserId,
                    IssuedAt = x.IssuedAt,
                    DueDate = x.DueDate,
                    ReturnedAt = x.ReturnedAt,
                    ReturnedByUserId = x.ReturnedByUserId,
                    Status = x.Status
                })
                .ToListAsync(cancellationToken);
        }

        public async Task SendReminderLogAsync(string bookIssueId, SendLibraryReminderDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.SentByUserId))
                throw new ValidationException("SentByUserId is required.");

            var issue = await _context.BookIssues.AsNoTracking().FirstOrDefaultAsync(x => x.Id == bookIssueId, cancellationToken);
            if (issue == null) throw new NotFoundException("Book issue not found.");

            _context.LibraryReminders.Add(new LibraryReminderLog
            {
                Id = Guid.NewGuid().ToString(),
                BookIssueId = bookIssueId,
                SentToUserId = issue.BorrowerUserId,
                ChannelType = request.ChannelType,
                SentAt = DateAndTime.NP,
                CreatedByUserId = request.SentByUserId
            });

            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<bool> ValidateBookIssueOwnershipAsync(string schoolId, string bookIssueId, CancellationToken cancellationToken = default)
        {
            return _context.BookIssues.AsNoTracking()
                .AnyAsync(x => x.Id == bookIssueId && x.SchoolId == schoolId, cancellationToken);
        }

        private async Task<bool> CanBorrowAsync(IssueBookDto request, CancellationToken cancellationToken)
        {
            var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.BookId && x.SchoolId == request.SchoolId && !x.IsDeleted && x.IsActive, cancellationToken);
            if (book == null) throw new NotFoundException("Book not found.");

            var issuedCountForBook = await _context.BookIssues.AsNoTracking()
                .CountAsync(x => x.BookId == request.BookId && x.Status == BookIssueStatus.Issued, cancellationToken);

            if (issuedCountForBook >= book.Quantity) return false;

            var activeBorrowedByUser = await _context.BookIssues.AsNoTracking()
                .CountAsync(x => x.BorrowerUserId == request.BorrowerUserId && x.Status == BookIssueStatus.Issued, cancellationToken);

            var schoolLimit = await _context.Schools.AsNoTracking()
                .Where(x => x.Id == request.SchoolId && !x.IsDeleted)
                .Select(x => new { x.StudentBorrowLimit, x.TeacherBorrowLimit })
                .FirstOrDefaultAsync(cancellationToken);

            if (schoolLimit == null) throw new NotFoundException("School not found.");

            if (request.BorrowerRoleType == BorrowerRoleType.Student)
            {
                if (string.IsNullOrWhiteSpace(request.StudentId)) throw new ValidationException("StudentId is required for student borrower.");

                var studentExists = await _context.Students.AsNoTracking()
                    .AnyAsync(x => x.Id == request.StudentId && x.ApplicationUserId == request.BorrowerUserId && x.SchoolId == request.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);
                if (!studentExists) throw new NotFoundException("Student profile not found.");

                return activeBorrowedByUser < schoolLimit.StudentBorrowLimit;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(request.TeacherId)) throw new ValidationException("TeacherId is required for teacher borrower.");

                var teacherExists = await _context.Teachers.AsNoTracking()
                    .AnyAsync(x => x.Id == request.TeacherId && x.ApplicationUserId == request.BorrowerUserId && x.SchoolId == request.SchoolId && x.IsActive && !x.IsDeleted, cancellationToken);
                if (!teacherExists) throw new NotFoundException("Teacher profile not found.");

                return activeBorrowedByUser < schoolLimit.TeacherBorrowLimit;
            }
        }

        private static void ValidateIssueRequest(IssueBookDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("SchoolId is required.");
            if (string.IsNullOrWhiteSpace(request.BookId)) throw new ValidationException("BookId is required.");
            if (string.IsNullOrWhiteSpace(request.BorrowerUserId)) throw new ValidationException("BorrowerUserId is required.");
            if (string.IsNullOrWhiteSpace(request.IssuedByUserId)) throw new ValidationException("IssuedByUserId is required.");
            if (request.DueDate < DateOnly.FromDateTime(DateAndTime.NP)) throw new ValidationException("DueDate cannot be in the past.");
        }
    }
}
