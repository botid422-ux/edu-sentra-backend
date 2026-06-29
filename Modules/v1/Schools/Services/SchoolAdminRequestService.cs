using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Services
{
    public class SchoolAdminRequestService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SchoolAdminRequestService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<SchoolAdminRequestDto> CreateAsync(string schoolId, string requestedByUserId, CreateSchoolAdminRequestDto request, CancellationToken cancellationToken = default)
        {
            var pendingExists = await _context.SchoolAdminRequests.AsNoTracking()
                .AnyAsync(x => x.SchoolId == schoolId && x.Status == ReviewStatus.Pending, cancellationToken);
            if (pendingExists) throw new ConflictException("Pending school admin request already exists.");

            var entity = new SchoolAdminRequest
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = schoolId,
                RequestedByUserId = requestedByUserId,
                ProposedFullName = request.FullName.Trim(),
                ProposedPhoneNumber = request.PhoneNumber.Trim(),
                ProposedEmail = request.Email?.Trim(),
                ProposedDateOfBirth = request.DateOfBirth,
                ProposedAddress = request.Address?.Trim(),
                Reason = request.Reason?.Trim(),
                Status = ReviewStatus.Pending,
                CreatedByUserId = requestedByUserId
            };

            _context.SchoolAdminRequests.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<List<SchoolAdminRequestDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.SchoolAdminRequests.AsNoTracking()
                .Where(x => x.SchoolId == schoolId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<SchoolAdminRequestDto>> GetPendingAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SchoolAdminRequests.AsNoTracking()
                .Where(x => x.Status == ReviewStatus.Pending)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => MapDto(x))
                .ToListAsync(cancellationToken);
        }

        public async Task<SchoolAdminRequestDto> ReviewAsync(string requestId, string reviewedByUserId, ReviewSchoolAdminRequestDto request, CancellationToken cancellationToken = default)
        {
            var entity = await _context.SchoolAdminRequests.FirstOrDefaultAsync(x => x.Id == requestId, cancellationToken);
            if (entity == null) throw new NotFoundException("School admin request not found.");
            if (entity.Status != ReviewStatus.Pending) throw new ConflictException("Only pending requests can be reviewed.");

            if (request.Action == ReviewStatus.Approved)
            {
                var existingUser = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == entity.ProposedPhoneNumber && !x.IsDeleted, cancellationToken);
                if (existingUser != null) throw new ConflictException("Proposed phone number is already in use.");

                var user = new ApplicationUser
                {
                    Id = Guid.NewGuid().ToString(),
                    FullName = entity.ProposedFullName,
                    UserName = entity.ProposedPhoneNumber,
                    PhoneNumber = entity.ProposedPhoneNumber,
                    Email = entity.ProposedEmail,
                    DateOfBirth = entity.ProposedDateOfBirth,
                    Address = entity.ProposedAddress,
                    PhoneNumberConfirmed = false,
                    EmailConfirmed = false,
                    IsDeleted = false
                };

                var password = request.GenerateTemporaryPassword ? $"Sm@{Random.Shared.Next(100000, 999999)}" : "Temp@123";
                var createResult = await _userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    throw new ConflictException($"Failed to create school admin user: {string.Join("; ", createResult.Errors.Select(e => e.Description))}");
                }

                await _userManager.AddToRoleAsync(user, "schooladmin");

                var schoolAdmin = new SchoolAdmin
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = entity.SchoolId,
                    ApplicationUserId = user.Id,
                    ApprovedByUserId = reviewedByUserId,
                    ApprovedAt = DateAndTime.NP,
                    IsActive = true,
                    CreatedByUserId = reviewedByUserId
                };

                _context.SchoolAdmins.Add(schoolAdmin);
                await _context.SaveChangesAsync(cancellationToken);

                entity.ApprovedSchoolAdminId = schoolAdmin.Id;
            }

            entity.Status = request.Action;
            entity.ReviewRemarks = request.Remarks;
            entity.ReviewedByUserId = reviewedByUserId;
            entity.ReviewedAt = DateAndTime.NP;
            entity.UpdatedByUserId = reviewedByUserId;
            entity.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        public async Task<List<SchoolAdminDto>> GetActiveAdminsBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.SchoolAdmins.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && x.IsActive)
                .Select(x => new SchoolAdminDto
                {
                    SchoolAdminId = x.Id,
                    UserId = x.ApplicationUserId,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber ?? string.Empty : string.Empty,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        public Task<bool> ValidateRequestOwnershipAsync(string schoolId, string requestId, CancellationToken cancellationToken = default)
        {
            return _context.SchoolAdminRequests.AsNoTracking().AnyAsync(x => x.Id == requestId && x.SchoolId == schoolId, cancellationToken);
        }

        private static SchoolAdminRequestDto MapDto(SchoolAdminRequest x)
        {
            return new SchoolAdminRequestDto
            {
                RequestId = x.Id,
                SchoolId = x.SchoolId,
                RequestedByUserId = x.RequestedByUserId,
                FullName = x.ProposedFullName,
                PhoneNumber = x.ProposedPhoneNumber,
                Email = x.ProposedEmail,
                DateOfBirth = x.ProposedDateOfBirth,
                Address = x.ProposedAddress,
                Reason = x.Reason ?? string.Empty,
                Status = x.Status,
                ReviewedByUserId = x.ReviewedByUserId,
                ReviewedAtUtc = x.ReviewedAt
            };
        }
    }
   
}
