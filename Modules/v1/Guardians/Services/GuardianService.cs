using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Infrastructure.Services;
using SchoolManagement.Modules.v1.Files.Services;
using SchoolManagement.Modules.v1.Guardians.Models.Dtos;
using SchoolManagement.Modules.v1.Guardians.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Students.Models.Dtos;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace SchoolManagement.Modules.v1.Guardians.Services
{
    public class GuardianService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FileService _fileService;

        public GuardianService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, FileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

        //=======================
        public async Task<GuardianDto> CreateFullGuardianAsync(string actorUserId, CreateGuardianFullDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.FullName)) throw new ValidationException("Full name is required.");
            if (string.IsNullOrWhiteSpace(request.SchoolId)) throw new ValidationException("School is required.");
            if (string.IsNullOrWhiteSpace(request.Password)) throw new ValidationException("Password is required.");

            var normalizedPhone = request.PhoneNumber?.Trim();
            var normalizedEmail = request.Email?.Trim();

            if (!string.IsNullOrWhiteSpace(normalizedEmail) && await _userManager.Users.AnyAsync(x => x.Email == normalizedEmail && !x.IsDeleted, cancellationToken))
                throw new ConflictException("Email is already in use.");
            if (!string.IsNullOrWhiteSpace(normalizedPhone) && await _userManager.Users.AnyAsync(x => x.PhoneNumber == normalizedPhone && !x.IsDeleted, cancellationToken))
                throw new ConflictException("Phone number is already in use.");

            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName.Trim(),
                UserName = request.FullName.Trim().Replace(" ", "") + RandomNumberGenerator.GetInt32(1000, 9999),
                PhoneNumber = normalizedPhone,
                Email = normalizedEmail,
                PhoneNumberConfirmed = false,
                EmailConfirmed = false,
                IsDeleted = false
            };

            if (!string.IsNullOrWhiteSpace(request.ProfilePictureId))
            {
                if (await _fileService.IsFileAvailable(request.ProfilePictureId, cancellationToken))
                    newUser.ProfilePhotoFileId = request.ProfilePictureId;
                else
                    throw new NotFoundException("Profile picture file not found.");
            }

            var createUserResult = await _userManager.CreateAsync(newUser, request.Password);
            if (!createUserResult.Succeeded)
            {
                var errors = string.Join("; ", createUserResult.Errors.Select(x => x.Description));
                throw new ValidationException($"User registration failed: {errors}");
            }

            await _userManager.AddToRoleAsync(newUser, "guardian");

            var guardian = new Guardian
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                ApplicationUserId = newUser.Id,
                ApprovedByUserId = actorUserId,
                ApprovedAt = DateAndTime.NP,
                IsActive = true,
                IsDeleted = false,
                CreatedByUserId = actorUserId
            };

            _context.Guardians.Add(guardian);
            await _context.SaveChangesAsync(cancellationToken);

            if (request.StudentLinks != null && request.StudentLinks.Count > 0)
            {
                foreach (var link in request.StudentLinks)
                {
                    if (string.IsNullOrWhiteSpace(link.StudentId))
                        throw new ValidationException("Student id is required for each link.");
                    if (string.IsNullOrWhiteSpace(link.GuardianRelationshipTypeId))
                        throw new ValidationException("Guardian relationship type id is required for each link.");

                    _context.GuardianStudentLinks.Add(new GuardianStudentLink
                    {
                        Id = Guid.NewGuid().ToString(),
                        GuardianId = guardian.Id,
                        StudentId = link.StudentId,
                        GuardianRelationshipTypeId = link.GuardianRelationshipTypeId,
                        IsPrimary = link.IsPrimary,
                        ApprovedByUserId = actorUserId,
                        ApprovedAt = DateAndTime.NP,
                        IsActive = true,
                        CreatedByUserId = actorUserId
                    });
                }
                await _context.SaveChangesAsync(cancellationToken);
            }

            return await GetDtoByIdAsync(guardian.Id, cancellationToken);
        }

        //=======================
        public async Task<GuardianDto> UpdateFullGuardianAsync(string actorUserId, string guardianId, UpdateGuardianFullDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.FullName)) throw new ValidationException("Full name is required.");

            var guardian = await _context.Guardians
                .Include(x => x.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == guardianId && !x.IsDeleted, cancellationToken);
            if (guardian == null) throw new NotFoundException("Guardian not found.");
            if (guardian.ApplicationUser == null) throw new NotFoundException("Associated user not found.");

            var user = guardian.ApplicationUser;
            var normalizedPhone = request.PhoneNumber?.Trim();
            var normalizedEmail = request.Email?.Trim();

            if (!string.IsNullOrWhiteSpace(normalizedEmail) && await _userManager.Users.AnyAsync(x => x.Email == normalizedEmail && !x.IsDeleted && x.Id != user.Id, cancellationToken))
                throw new ConflictException("Email is already in use.");
            if (!string.IsNullOrWhiteSpace(normalizedPhone) && await _userManager.Users.AnyAsync(x => x.PhoneNumber == normalizedPhone && !x.IsDeleted && x.Id != user.Id, cancellationToken))
                throw new ConflictException("Phone number is already in use.");

            if (!string.IsNullOrWhiteSpace(request.ProfilePictureId) && request.ProfilePictureId != user.ProfilePhotoFileId)
            {
                if (await _fileService.IsFileAvailable(request.ProfilePictureId, cancellationToken))
                    user.ProfilePhotoFileId = request.ProfilePictureId;
                else
                    throw new NotFoundException("Profile picture file not found.");
            }

            user.FullName = request.FullName.Trim();
            user.PhoneNumber = normalizedPhone;
            user.Email = normalizedEmail;
            user.UpdatedAt = DateAndTime.NP;

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, token, request.Password);
                if (!resetResult.Succeeded)
                {
                    var errors = string.Join("; ", resetResult.Errors.Select(x => x.Description));
                    throw new ValidationException($"Password update failed: {errors}");
                }
            }

            guardian.IsActive = request.IsActive;
            guardian.UpdatedByUserId = actorUserId;
            guardian.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            // Replace student links
            var existingLinks = await _context.GuardianStudentLinks
                .Where(x => x.GuardianId == guardianId)
                .ToListAsync(cancellationToken);
            _context.GuardianStudentLinks.RemoveRange(existingLinks);

            if (request.StudentLinks != null && request.StudentLinks.Count > 0)
            {
                foreach (var link in request.StudentLinks)
                {
                    if (string.IsNullOrWhiteSpace(link.StudentId))
                        throw new ValidationException("Student id is required for each link.");
                    if (string.IsNullOrWhiteSpace(link.GuardianRelationshipTypeId))
                        throw new ValidationException("Guardian relationship type id is required for each link.");

                    _context.GuardianStudentLinks.Add(new GuardianStudentLink
                    {
                        Id = Guid.NewGuid().ToString(),
                        GuardianId = guardianId,
                        StudentId = link.StudentId,
                        GuardianRelationshipTypeId = link.GuardianRelationshipTypeId,
                        IsPrimary = link.IsPrimary,
                        ApprovedByUserId = actorUserId,
                        ApprovedAt = DateAndTime.NP,
                        IsActive = true,
                        CreatedByUserId = actorUserId
                    });
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetDtoByIdAsync(guardianId, cancellationToken);
        }

        //=======================
        public async Task DeleteAsync(string guardianId, string deletedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Guardians.FirstOrDefaultAsync(x => x.Id == guardianId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Guardian not found.");

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.DeletedByUserId = deletedByUserId;
            entity.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=======================
        public async Task<List<GuardianSummaryDto>> GetGuardiansBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.Guardians.AsNoTracking()
                .Include(x => x.ApplicationUser)
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new GuardianSummaryDto
                {
                    GuardianId = x.Id,
                    SchoolId = x.SchoolId,
                    ApplicationUserId = x.ApplicationUserId,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber : null,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    ProfilePictureId = x.ApplicationUser != null ? x.ApplicationUser.ProfilePhotoFileId : null,
                    IsActive = x.IsActive,
                    ApprovedByUserId = x.ApprovedByUserId,
                    ApprovedAt = x.ApprovedAt,
                    NoOfChildren = x.GuardianStudentLinks.Count(l => l.IsActive)
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<GuardianDto> GetDtoByIdAsync(string guardianId, CancellationToken cancellationToken)
        {
            var dto = await _context.Guardians.AsNoTracking()
                .Include(x => x.ApplicationUser)
                .Where(x => x.Id == guardianId && !x.IsDeleted)
                .Select(x => new GuardianDto
                {
                    GuardianId = x.Id,
                    SchoolId = x.SchoolId,
                    ApplicationUserId = x.ApplicationUserId,
                    FullName = x.ApplicationUser != null ? x.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.ApplicationUser != null ? x.ApplicationUser.PhoneNumber : null,
                    Email = x.ApplicationUser != null ? x.ApplicationUser.Email : null,
                    ProfilePictureId = x.ApplicationUser != null ? x.ApplicationUser.ProfilePhotoFileId : null,
                    IsActive = x.IsActive,
                    ApprovedByUserId = x.ApprovedByUserId,
                    ApprovedAt = x.ApprovedAt,
                    StudentLinks = x.GuardianStudentLinks.Where(l => l.IsActive).Select(l => new GuardianLinkDto
                    {
                        GuardianStudentLinkId = l.Id,
                        GuardianId = l.GuardianId,
                        StudentId = l.StudentId,
                        GuardianRelationshipTypeId = l.GuardianRelationshipTypeId,
                        IsPrimary = l.IsPrimary,
                        IsActive = l.IsActive,
                        ApprovedByUserId = l.ApprovedByUserId,
                        ApprovedAt = l.ApprovedAt
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (dto == null) throw new NotFoundException("Guardian not found.");
            return dto;
        }

        //=======================
        public async Task<List<GuardianStudentWithDetailsDto>> GetGuardianStudentsAsync(string guardianId, CancellationToken cancellationToken = default)
        {
            var guardianExists = await _context.Guardians.AsNoTracking()
                .AnyAsync(x => x.Id == guardianId && !x.IsDeleted, cancellationToken);
            if (!guardianExists) throw new NotFoundException("Guardian not found.");

            return await _context.GuardianStudentLinks.AsNoTracking()
                .Where(x => x.GuardianId == guardianId && x.IsActive && x.Student != null && !x.Student.IsDeleted)
                .Select(x => new GuardianStudentWithDetailsDto
                {
                    StudentId = x.Student.Id,
                    SchoolId = x.Student.SchoolId,
                    SchoolName = x.Student.School != null ? x.Student.School.Name : string.Empty,
                    ApplicationUserId = x.Student.ApplicationUserId,
                    FullName = x.Student.ApplicationUser != null ? x.Student.ApplicationUser.FullName : string.Empty,
                    PhoneNumber = x.Student.ApplicationUser != null ? x.Student.ApplicationUser.PhoneNumber : null,
                    Email = x.Student.ApplicationUser != null ? x.Student.ApplicationUser.Email : null,
                    AdmissionNumber = x.Student.AdmissionNumber,
                    IsActive = x.Student.IsActive,
                    ApprovedByUserId = x.Student.ApprovedByUserId,
                    ApprovedAt = x.Student.ApprovedAt,
                    RollNumber = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.RollNumber)
                        .FirstOrDefault(),
                    AcademicYearId = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.AcademicYearId)
                        .FirstOrDefault(),
                    AcademicYearName = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.AcademicYear != null ? e.AcademicYear.Name : null)
                        .FirstOrDefault(),
                    AcademicClassId = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.AcademicClassId)
                        .FirstOrDefault(),
                    AcademicClassName = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.AcademicClass != null ? e.AcademicClass.Name : null)
                        .FirstOrDefault(),
                    SectionId = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.SectionId)
                        .FirstOrDefault(),
                    SectionName = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.Section != null ? e.Section.Name : null)
                        .FirstOrDefault(),
                    EnrollmentStatus = x.Student.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Active)
                        .Select(e => e.Status.ToString())
                        .FirstOrDefault(),
                    GuardianStudentLinkId = x.Id,
                    GuardianRelationshipTypeId = x.GuardianRelationshipTypeId,
                    GuardianRelationshipTypeName = x.GuardianRelationshipType != null ? x.GuardianRelationshipType.Name : string.Empty,
                    IsPrimary = x.IsPrimary
                })
                .ToListAsync(cancellationToken);
        }
    }
}
