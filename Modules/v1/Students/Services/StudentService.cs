using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Dtos;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Files.Services;
using SchoolManagement.Modules.v1.Students.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace SchoolManagement.Modules.v1.Students.Services
{
    public class StudentService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FileService _fileService;

        public StudentService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, FileService fileService)
        {
            _context = context;
            _userManager = userManager;
            _fileService = fileService;
        }

      
        //================================================================================================================
        public async Task<StudentOperationResultDto> OpenRegisterStudentAsync(OpenStudentRegistrationRequestDto request, CancellationToken cancellationToken = default)
        {
            ValidateOpenRegistrationRequest(request);

            var school = await _context.Schools.AsNoTracking().FirstOrDefaultAsync(x => x.PublicId == request.SchoolPublicId && !x.IsDeleted && x.Status == SchoolStatus.Active, cancellationToken);

            if (school == null) { throw new NotFoundException("School not found or inactive.");  }
                       

            var normalizedPhone = request.PhoneNumber.Trim();
            if (await _userManager.Users.AnyAsync(x => x.PhoneNumber == normalizedPhone && !x.IsDeleted, cancellationToken))
            { throw new ConflictException("Phone number is already in use.");  }

            var normalizedEmail = request.Email?.Trim();
            if (!string.IsNullOrWhiteSpace(normalizedEmail) && await _userManager.Users.AnyAsync(x => x.Email == normalizedEmail && !x.IsDeleted, cancellationToken))
            { throw new ConflictException("Email is already in use."); }

            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.FullName.Trim(),
                UserName = request.FullName.Trim().Replace(" ", "") + RandomNumberGenerator.GetInt32(1000, 9999),
                PhoneNumber = normalizedPhone,
                Email = normalizedEmail,
                DateOfBirth = request.DateOfBirth,
                Address = request.Address?.Trim(),
                PhoneNumberConfirmed = false,
                EmailConfirmed = false,
                IsDeleted = false
            };

            var createUserResult = await _userManager.CreateAsync(newUser, request.Password);
            if (!createUserResult.Succeeded)
            {
                var errors = string.Join("; ", createUserResult.Errors.Select(x => x.Description));
                throw new ValidationException($"User registration failed: {errors}");
            }

            await _userManager.AddToRoleAsync(newUser, "student");

            var application = new StudentApplication
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = school.Id,
                ApplicationUserId = newUser.Id,               
                Status = ReviewStatus.Pending,
                AttemptCount = 1,
                RejectionCount = 0
            };

            _context.StudentApplications.Add(application);
            await _context.SaveChangesAsync(cancellationToken);

            return new StudentOperationResultDto
            {
                UserId = newUser.Id,
                SchoolId = school.Id,
                StudentApplicationId = application.Id,
                Message = "Student application submitted successfully."
            };
        }


        //================================================================================================================
        public async Task<StudentOperationResultDto> CreateStudentBySchoolAdminAsync(string? schoolAdminUserId, SchoolAdminCreateStudentRequestDto request, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(schoolAdminUserId)) { throw new ForbiddenException("Unauthorized access.");  }

            ValidateSchoolAdminCreateRequest(request);

            var schoolAdmin = await _context.SchoolAdmins.AsNoTracking().FirstOrDefaultAsync(x => x.ApplicationUserId == schoolAdminUserId && x.IsActive, cancellationToken);

            if (schoolAdmin == null)
            { throw new ForbiddenException("School admin profile not found."); }

            await EnsureSchoolAcademicReferencesAsync(schoolAdmin.SchoolId, request.AcademicYearId, request.AcademicClassId, request.SectionId, cancellationToken);

            var normalizedPhone = request.PhoneNumber.Trim();
            if (await _userManager.Users.AnyAsync(x => x.PhoneNumber == normalizedPhone && !x.IsDeleted, cancellationToken))
            { throw new ConflictException("Phone number is already in use."); }

            var normalizedEmail = request.Email?.Trim();
            
            try
            {
                var newUser = new ApplicationUser
                {
                    Id = Guid.NewGuid().ToString(),
                    FullName = request.FullName.Trim(),
                    UserName = request.FullName.Trim().Replace(" ", string.Empty) + RandomNumberGenerator.GetInt32(10000, 99999).ToString(),
                    PhoneNumber = normalizedPhone,
                    Email = normalizedEmail,
                    DateOfBirth = request.DateOfBirth,
                    Address = request.Address?.Trim(),
                    PhoneNumberConfirmed = true,
                    EmailConfirmed = true,
                    IsDeleted = false
                };

                var createUserResult = await _userManager.CreateAsync(newUser, request.Password);
                if (!createUserResult.Succeeded)
                {
                    var errors = string.Join("; ", createUserResult.Errors.Select(x => x.Description));
                    throw new ValidationException($"User registration failed: {errors}");
                }
                await _userManager.AddToRoleAsync(newUser, "student");

                if (request.ProfilePictureId != null)
                {
                    if (await _fileService.IsFileAvailable(request.ProfilePictureId, cancellationToken))
                        newUser.ProfilePhotoFileId = request.ProfilePictureId;
                    else
                        throw new NotFoundException("Profile picture file not found.");
                }

                var student = new Student
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = schoolAdmin.SchoolId,
                    ApplicationUserId = newUser.Id,
                    RollNumber= request.RollNumber,
                    AdmissionNumber = RandomNumberGenerator.GetInt32(100000, 999999).ToString(), // Generate a random 6-digit admission number      
                    ApprovedByUserId = schoolAdminUserId,
                    ApprovedAt = DateAndTime.NP,
                    IsActive = true,
                    IsDeleted = false
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync(cancellationToken);

                var enrollment = new Enrollment
                {
                    Id = Guid.NewGuid().ToString(),
                    SchoolId = schoolAdmin.SchoolId,
                    AcademicYearId = request.AcademicYearId,
                    StudentId = student.Id,
                    AcademicClassId = request.AcademicClassId,                    
                    RollNumber = request.RollNumber?.Trim(),
                    StartDate = DateOnly.FromDateTime(DateAndTime.NP),
                    Status = EnrollmentStatus.Active
                };
                if(!string.IsNullOrEmpty(request.SectionId))
                {
                    enrollment.SectionId =request.SectionId.Trim();
                }                
                _context.Enrollment.Add(enrollment);
                await _context.SaveChangesAsync(cancellationToken);

                return new StudentOperationResultDto
                {
                    UserId = newUser.Id,
                    SchoolId = schoolAdmin.SchoolId,
                    StudentId = student.Id,
                    Message = "Student created successfully."
                };
            }
            catch (Exception ex) 
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber, cancellationToken);
                if (user != null)
                {
                    var student = await _context.Students.FirstOrDefaultAsync(s => s.ApplicationUserId == user.Id, cancellationToken);
                    if (student != null)
                    {
                        var enrollment = await _context.Enrollment.FirstOrDefaultAsync(e => e.StudentId == student.Id, cancellationToken);
                        if (enrollment != null)
                        {
                            _context.Enrollment.Remove(enrollment);
                        }
                        _context.Students.Remove(student);
                    }
                    await _userManager.DeleteAsync(user);
                    await _context.SaveChangesAsync(cancellationToken);
                }
                throw;
            }          
                
        }

        //================================================================================================================
        public async Task<List<StudentDto>> GetBySchoolAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.Students.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(MapStudentDto())
                .ToListAsync(cancellationToken);
        }

        //================================================================================================================
        public async Task<List<StudentWithDetailsDto>> GetBySchoolWithDetailsAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return await _context.Students.AsNoTracking()
                .Where(x => x.SchoolId == schoolId && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .Select(MapStudentWithDetailsDto())
                .ToListAsync(cancellationToken);
        }

        //================================================================================================================
        public async Task<StudentDto> UpdateStudentDetailsAsync(string studentId, UpdateStudentDetailsDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students
                .Include(s => s.ApplicationUser)
                .FirstOrDefaultAsync(x => x.Id == studentId && !x.IsDeleted, cancellationToken);

            if (student == null) throw new NotFoundException("Student not found.");

            var normalizedPhone = request.PhoneNumber.Trim();
            if (student.ApplicationUser!.PhoneNumber != normalizedPhone)
            {
                if (await _userManager.Users.AnyAsync(x => x.PhoneNumber == normalizedPhone && !x.IsDeleted && x.Id != student.ApplicationUserId, cancellationToken))
                    throw new ConflictException("Phone number is already in use by another user.");
            }

            var normalizedEmail = request.Email?.Trim();
            if (!string.IsNullOrWhiteSpace(normalizedEmail) && student.ApplicationUser.Email != normalizedEmail)
            {
                if (await _userManager.Users.AnyAsync(x => x.Email == normalizedEmail && !x.IsDeleted && x.Id != student.ApplicationUserId, cancellationToken))
                    throw new ConflictException("Email is already in use by another user.");
            }

            if (request.ProfilePictureId != null && student.ApplicationUser.ProfilePhotoFileId != request.ProfilePictureId)
            {
                if (await _fileService.IsFileAvailable(request.ProfilePictureId, cancellationToken))
                    student.ApplicationUser.ProfilePhotoFileId = request.ProfilePictureId;
                else
                    throw new NotFoundException("Profile picture file not found.");
            }

            student.ApplicationUser.FullName = request.FullName.Trim();
            student.ApplicationUser.PhoneNumber = normalizedPhone;
            student.ApplicationUser.Email = normalizedEmail;
            student.ApplicationUser.DateOfBirth = request.DateOfBirth;
            student.ApplicationUser.Address = request.Address?.Trim();
            student.ApplicationUser.UpdatedAt = DateAndTime.NP;

            student.RollNumber = request.RollNumber?.Trim() ?? student.RollNumber;
            student.AdmissionNumber = request.AdmissionNumber?.Trim() ?? student.AdmissionNumber;
            student.UpdatedByUserId = actorUserId;
            student.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(student.Id, cancellationToken);
        }

        //================================================================================================================
        public async Task<StudentDto> GetByIdAsync(string studentId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.AsNoTracking()
                .Where(x => x.Id == studentId && !x.IsDeleted)
                .Select(MapStudentDto())
                .FirstOrDefaultAsync(cancellationToken);

            if (student == null) throw new NotFoundException("Student not found.");
            return student;
        }

        //================================================================================================================
        public async Task<StudentDto?> GetByUserIdAsync(string applicationUserId, CancellationToken cancellationToken = default)
        {
            return await _context.Students.AsNoTracking()
                .Where(x => x.ApplicationUserId == applicationUserId && !x.IsDeleted)
                .Select(MapStudentDto())
                .FirstOrDefaultAsync(cancellationToken);
        }

        //================================================================================================================
        public async Task<StudentDto> UpdateStatusAsync(string studentId, UpdateStudentStatusDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == studentId && !x.IsDeleted, cancellationToken);
            if (student == null) throw new NotFoundException("Student not found.");

            student.IsActive = request.IsActive;
            student.UpdatedByUserId = actorUserId;
            student.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(student.Id, cancellationToken);
        }

        //================================================================================================================
        public async Task DeleteAsync(string studentId, string actorUserId, CancellationToken cancellationToken = default)
        {
            var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == studentId && !x.IsDeleted, cancellationToken);
            if (student == null) throw new NotFoundException("Student not found.");

            student.IsDeleted = true;
            student.IsActive = false;
            student.DeletedByUserId = actorUserId;
            student.DeletedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //================================================================================================================
        public Task<bool> ValidateStudentOwnershipAsync(string schoolId, string studentId, CancellationToken cancellationToken = default)
        {
            return _context.Students.AsNoTracking()
                .AnyAsync(x => x.Id == studentId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
        }
        //================================================================================================================
        private static void ValidateOpenRegistrationRequest(OpenStudentRegistrationRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolPublicId)) throw new ValidationException("School public id is required.");
            if (string.IsNullOrWhiteSpace(request.FullName)) throw new ValidationException("Full name is required.");
            if (string.IsNullOrWhiteSpace(request.PhoneNumber)) throw new ValidationException("Phone number is required.");
            if (string.IsNullOrWhiteSpace(request.Password)) throw new ValidationException("Password is required.");         
        }

        //================================================================================================================
        private static void ValidateSchoolAdminCreateRequest(SchoolAdminCreateStudentRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Email)) throw new ValidationException("Email is required");
            if (string.IsNullOrWhiteSpace(request.FullName)) throw new ValidationException("Full name is required.");
            if (string.IsNullOrWhiteSpace(request.PhoneNumber)) throw new ValidationException("Phone number is required.");
            if (string.IsNullOrWhiteSpace(request.Password)) throw new ValidationException("Password is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicYearId)) throw new ValidationException("Academic year is required.");
            if (string.IsNullOrWhiteSpace(request.AcademicClassId)) throw new ValidationException("Academic class is required.");
        }

        //================================================================================================================
        private async Task EnsureSchoolAcademicReferencesAsync(string schoolId, string academicYearId, string academicClassId, string? sectionId, CancellationToken cancellationToken)
        {
            var academicYearExists = await _context.AcademicYears.AsNoTracking()
                                                                  .AnyAsync(x => x.Id == academicYearId && x.SchoolId == schoolId && !x.IsDeleted, cancellationToken);
            if (!academicYearExists)
            {
                throw new NotFoundException("Academic year not found for this school.");
            }
            var academicClassExists = await _context.AcademicClasses.AsNoTracking()
                                                                    .AnyAsync(x => x.Id == academicClassId && x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.IsActive, cancellationToken);

            if (!academicClassExists){ throw new NotFoundException("Academic class not found for this school."); }

            if (!string.IsNullOrEmpty(sectionId))
            {
                var sectionExists = await _context.Sections.AsNoTracking()
                                                           .AnyAsync(x => x.Id == sectionId && x.SchoolId == schoolId && x.AcademicYearId == academicYearId && x.AcademicClassId == academicClassId && x.IsActive, cancellationToken);
                if (!sectionExists)
                { throw new NotFoundException("This Section is not available on this class"); }
            }
        }

        //================================================================================================================
        private static System.Linq.Expressions.Expression<Func<Student, StudentDto>> MapStudentDto()
        {
            return s => new StudentDto
            {
                StudentId = s.Id,
                SchoolId = s.SchoolId,
                ApplicationUserId = s.ApplicationUserId,
                FullName = s.ApplicationUser != null ? s.ApplicationUser.FullName : string.Empty,
                ProfilePictureId = s.ApplicationUser != null ? s.ApplicationUser.ProfilePhotoFileId : null,
                PhoneNumber = s.ApplicationUser != null ? s.ApplicationUser.PhoneNumber : null,
                Email = s.ApplicationUser != null ? s.ApplicationUser.Email : null,
                AdmissionNumber = s.AdmissionNumber,
                IsActive = s.IsActive,
                ApprovedByUserId = s.ApprovedByUserId,
                ApprovedAt = s.ApprovedAt
            };
        }

        //================================================================================================================
        private static System.Linq.Expressions.Expression<Func<Student, StudentWithDetailsDto>> MapStudentWithDetailsDto()
        {
            return s => new StudentWithDetailsDto
            {
                StudentId = s.Id,
                SchoolId = s.SchoolId,
                SchoolName = s.School != null ? s.School.Name : string.Empty,
                ApplicationUserId = s.ApplicationUserId,
                FullName = s.ApplicationUser != null ? s.ApplicationUser.FullName : string.Empty,
                ProfilePictureId = s.ApplicationUser != null ? s.ApplicationUser.ProfilePhotoFileId : null,
                PhoneNumber = s.ApplicationUser != null ? s.ApplicationUser.PhoneNumber : null,
                Email = s.ApplicationUser != null ? s.ApplicationUser.Email : null,
                AdmissionNumber = s.AdmissionNumber,
                IsActive = s.IsActive,
                ApprovedByUserId = s.ApprovedByUserId,
                ApprovedAt = s.ApprovedAt,
                RollNumber = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.RollNumber)
                    .FirstOrDefault(),
                AcademicYearId = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.AcademicYearId)
                    .FirstOrDefault(),
                AcademicYearName = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.AcademicYear != null ? e.AcademicYear.Name : null)
                    .FirstOrDefault(),
                AcademicClassId = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.AcademicClassId)
                    .FirstOrDefault(),
                AcademicClassName = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.AcademicClass != null ? e.AcademicClass.Name : null)
                    .FirstOrDefault(),
                SectionId = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.SectionId)
                    .FirstOrDefault(),
                SectionName = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.Section != null ? e.Section.Name : null)
                    .FirstOrDefault(),
                EnrollmentStatus = s.Enrollments
                    .Where(e => e.Status == EnrollmentStatus.Active)
                    .Select(e => e.Status.ToString())
                    .FirstOrDefault()
            };
        }
        //================================================================================================================
    }
}
