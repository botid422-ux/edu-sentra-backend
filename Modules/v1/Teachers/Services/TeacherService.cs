using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Files.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Dtos;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace SchoolManagement.Modules.v1.Teachers.Services
{
    public class TeacherService
    {
        private readonly ApplicationDbContext _context;
        private readonly FileService _fileService;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherService(ApplicationDbContext context, FileService fileService, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _fileService = fileService;
            _userManager = userManager;
        }

        //==============================================================================================================================\\
        public async Task<List<TeacherListItemDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.Teachers.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new TeacherListItemDto
                {
                    TeacherId = x.Id,
                    FullName = x.ApplicationUser.FullName,
                    ProfilePictureId = x.ApplicationUser.ProfilePhotoFileId,
                    IsActive = !x.IsDeleted
                })
                .ToListAsync(cancellationToken);
        }

        //==============================================================================================================================\\
        public async Task<TeacherDto> GetByIdAsync(string teacherId, CancellationToken cancellationToken = default)
        {
            var teacher = await _context.Teachers.AsNoTracking()
                                                    .Include(x => x.ApplicationUser)
                                                    .Where(x => x.Id == teacherId && !x.IsDeleted)
                                                    .Select(MapDto())
                                                    .FirstOrDefaultAsync(cancellationToken);

            if (teacher == null) throw new NotFoundException("Teacher not found.");
            return teacher; 
        }
        //==============================================================================================================================\\
        public async Task<TeacherDto?> GetByUserAsync(string applicationUserId, CancellationToken cancellationToken = default)
        {
            return await _context.Teachers.AsNoTracking()
                                            .Include(x => x.ApplicationUser)
                                            .Where(x => x.ApplicationUserId == applicationUserId && !x.IsDeleted)
                                            .Select(MapDto())
                                            .FirstOrDefaultAsync(cancellationToken);
        }
        //==============================================================================================================================\\
        public async Task<TeacherDto> CreateAsync(string creatorUserId, CreateTeacherByAdminDto request, CancellationToken cancellationToken = default)
        {
            var userExists = await _context.Users.AsNoTracking().AnyAsync(x => x.FullName==request.FullName || x.Email == request.Email || x.PhoneNumber==request.PhoneNumber, cancellationToken);
            if(userExists) { throw new ConflictException("User with the same details already exists."); }

            var creatorSchoolId = await _context.SchoolAdmins.AsNoTracking()
                                                            .Where(x => x.ApplicationUserId == creatorUserId)
                                                            .Select(x => x.SchoolId)
                                                            .FirstOrDefaultAsync(cancellationToken);

            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName,
                UserName = request.FullName.Trim().Replace(" ", "") + RandomNumberGenerator.GetInt32(1000, 9999),
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth,
                Address = request.Address?.Trim(),
                PhoneNumberConfirmed = false,
                EmailConfirmed = false,
                IsDeleted = false                              
            };

            if(request.ProfilePictureId != null)
            {
                if (await _fileService.IsFileAvailable(request.ProfilePictureId, cancellationToken))
                { newUser.ProfilePhotoFileId = request.ProfilePictureId; }
                else
                { throw new NotFoundException("Profile picture file not found."); }
            }        

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync(cancellationToken);

            var newTeacher = new Teacher
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = creatorSchoolId,
                ApplicationUserId = newUser.Id,
                Level = request.Level,
                Qualification = request.Qualification,
                ExpertiseSubject = request.ExpertiseSubject,
                TeachingStartDate = request.TeachingStartDate,
                ApprovedByUserId = creatorUserId,
                ApprovedAt = DateAndTime.NP,
                IsActive = true,
                IsDeleted = false,
                CreatedByUserId = creatorUserId
            };

            _context.Teachers.Add(newTeacher);
            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(newTeacher.Id, cancellationToken);
        }
        //==============================================================================================================================\\

        public async Task<TeacherDto> UpdateStatusAsync(string teacherId, UpdateTeacherStatusDto request, string updatedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Teachers.FirstOrDefaultAsync(x => x.Id == teacherId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Teacher not found.");

            entity.IsActive = request.IsActive;
            entity.UpdatedByUserId = updatedByUserId;
            entity.UpdatedAt = DateAndTime.NP;
            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(entity.Id, cancellationToken);
        }
        //==============================================================================================================================\\

        public async Task<TeacherDto> UpdateTeacherDetailsAsync(string teacherId, string? schoolId, UpdateTeacherDetailsDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.FullName))
                throw new ValidationException("FullName is required.");
            if (string.IsNullOrWhiteSpace(request.PhoneNumber))
                throw new ValidationException("PhoneNumber is required.");

            var teacher = await _context.Teachers
                .Include(t => t.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == teacherId && !x.IsDeleted, cancellationToken);

            if (teacher == null) throw new NotFoundException("Teacher not found.");
            if (!string.IsNullOrWhiteSpace(schoolId) && teacher.SchoolId != schoolId)
                throw new ForbiddenException("You do not have access to this school's data.");

            var normalizedPhone = request.PhoneNumber.Trim();
            if (teacher.ApplicationUser!.PhoneNumber != normalizedPhone)
            {
                if (await _userManager.Users.AnyAsync(x => x.PhoneNumber == normalizedPhone && !x.IsDeleted && x.Id != teacher.ApplicationUserId, cancellationToken))
                    throw new ConflictException("Phone number is already in use by another user.");
            }

            var normalizedEmail = request.Email?.Trim();
            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new ValidationException("Email is required.");
            if (teacher.ApplicationUser.Email != normalizedEmail)
            {
                if (await _userManager.Users.AnyAsync(x => x.Email == normalizedEmail && !x.IsDeleted && x.Id != teacher.ApplicationUserId, cancellationToken))
                    throw new ConflictException("Email is already in use by another user.");
            }

            if (request.ProfilePictureId != null && teacher.ApplicationUser.ProfilePhotoFileId != request.ProfilePictureId)
            {
                if (await _fileService.IsFileAvailable(request.ProfilePictureId, cancellationToken))
                { teacher.ApplicationUser.ProfilePhotoFileId = request.ProfilePictureId; }
                else
                { throw new NotFoundException("Profile picture file not found."); }
            }

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                if (teacher.ApplicationUser.UserName != null && teacher.ApplicationUser.UserName.Any(c => !char.IsLetterOrDigit(c)))
                {
                    var clean = new string(teacher.ApplicationUser.UserName.Where(char.IsLetterOrDigit).ToArray());
                    if (clean.Length > 0 && clean != teacher.ApplicationUser.UserName)
                        teacher.ApplicationUser.UserName = clean;
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(teacher.ApplicationUser);
                var resetResult = await _userManager.ResetPasswordAsync(teacher.ApplicationUser, token, request.Password);
                if (!resetResult.Succeeded)
                {
                    var errors = string.Join("; ", resetResult.Errors.Select(x => x.Description));
                    throw new ValidationException($"Password update failed: {errors}");
                }
            }

            teacher.ApplicationUser.FullName = request.FullName.Trim();
            teacher.ApplicationUser.PhoneNumber = normalizedPhone;
            teacher.ApplicationUser.Email = normalizedEmail;
            teacher.ApplicationUser.Address = request.Address?.Trim();
            teacher.ApplicationUser.DateOfBirth = request.DateOfBirth;
            teacher.ApplicationUser.UpdatedAt = DateAndTime.NP;

            teacher.Level = request.Level;
            teacher.Qualification = request.Qualification;
            teacher.ExpertiseSubject = request.ExpertiseSubject;
            teacher.TeachingStartDate = request.TeachingStartDate;
            teacher.IsActive = request.IsActive;
            teacher.UpdatedByUserId = actorUserId;
            teacher.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(teacher.Id, cancellationToken);
        }

        //==============================================================================================================================\\

        public async Task DeleteTeacherAsync(string teacherId, string deletedByUserId, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Teachers.FirstOrDefaultAsync(x => x.Id == teacherId && !x.IsDeleted, cancellationToken);
            if (entity == null) throw new NotFoundException("Teacher not found.");

            entity.IsDeleted = true;
            entity.IsActive = false;
            entity.DeletedByUserId = deletedByUserId;
            entity.DeletedAt = DateAndTime.NP;
            await _context.SaveChangesAsync(cancellationToken);
        }
        //==============================================================================================================================\\

        public Task<bool> ValidateTeacherOwnershipAsync(string schoolId, string teacherId, CancellationToken cancellationToken = default)
        {
            return _context.Teachers.AsNoTracking()
                .AnyAsync(x => x.Id == teacherId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }
        //==============================================================================================================================\\

        private static System.Linq.Expressions.Expression<Func<Teacher, TeacherDto>> MapDto()
        {
            return x => new TeacherDto
            {
                TeacherId = x.Id,
                FullName = x.ApplicationUser.FullName,
                PhoneNumber = x.ApplicationUser.PhoneNumber,
                ProfilePictureId = x.ApplicationUser.ProfilePhotoFileId,
                Email = x.ApplicationUser.Email,
                Level = x.Level,
                Address = x.ApplicationUser.Address,
                DateOfBirth = x.ApplicationUser.DateOfBirth,
                Qualification = x.Qualification,
                ExpertiseSubject = x.ExpertiseSubject,
                TeachingStartDate = x.TeachingStartDate,
                IsActive = x.IsActive
            };
         }
        //==============================================================================================================================\\

    }
}
  