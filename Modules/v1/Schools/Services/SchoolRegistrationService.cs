using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Infrastructure.Services.Email;
using SchoolManagement.Modules.v1.Files.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Enums;
using SchoolManagement.Modules.v1.Identity.Services;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Schema;

namespace SchoolManagement.Modules.v1.Schools.Services
{
    public class SchoolRegistrationService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FileService _fileService;
        private readonly OtpService _otpService;

        public SchoolRegistrationService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, FileService fileService, IEmailService emailService, OtpService otpService)
        {
            _context = context;
            _userManager = userManager;

            _fileService = fileService;
            _otpService = otpService;
        }

        //====================================================================================================||
        public async Task<object> StartRegistrationAsync(CreateSchoolRegistrationRequestDto request, CancellationToken cancellationToken = default)
        {
            ValidateCreateRequestSchoolInformation(request);

            var schoolEmailExists = await _context.Schools.AnyAsync(x => x.Email == request.Email && !x.IsDeleted, cancellationToken);

            if (schoolEmailExists) { throw new ConflictException("School email is already registered."); }

            var adminPhoneExists = await _userManager.Users.AnyAsync(x => x.PhoneNumber == request.AdminPhoneNumber && !x.IsDeleted, cancellationToken);

            if (adminPhoneExists) { throw new ConflictException("Admin phone number is already in use."); }

            var school = new School
            {
                Id = Guid.NewGuid().ToString(),
                Name = request.SchoolName,
                Address = request.Address,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                EstablishedDate = request.EstablishedDate,
                CountryId = request.CountryId,
                StateId = request.StateId,
                CityId = request.CityId,
                AcademicDetails = request.AcademicDetails,
                GradeRangeFrom = request.GradeRangeFrom,
                GradeRangeTo = request.GradeRangeTo,
            };
            _context.Schools.Add(school);
            if (request.LogoFile != null && request.LogoFile.Length >0)
            {
                var fileSavedResponse = await _fileService.UploadAsync(request.LogoFile, school.Id, null, true, cancellationToken);
                school.LogoFileId = fileSavedResponse.Id;
            }
            if (request.DocumentFile != null && request.DocumentFile.Count > 0)
            {
                var documentFileIds = new List<string>();
                foreach (var document in request.DocumentFile)
                {
                    var fileSavedResponse = await _fileService.UploadAsync(document, school.Id, null, true, cancellationToken);
                    documentFileIds.Add(fileSavedResponse.Id);
                }
                school.DocumentFileIds = documentFileIds;
            }

            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = request.AdminName,
                UserName = request.AdminName.Replace(" ", string.Empty) + RandomNumberGenerator.GetInt32(100000, 999999).ToString(),
                PhoneNumber = request.AdminPhoneNumber,
                PhoneNumberConfirmed = false,
                Email = request.AdminEmail,
                EmailConfirmed = false
            };

            var schoolAdmin = new SchoolAdmin
            {
                SchoolId=school.Id,
                ApplicationUserId = newUser.Id,
                IsActive = true
            };
            var result = await _userManager.CreateAsync(newUser, request.AdminPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new Exception("User registration failed: " + errors);
            }
            await _userManager.AddToRoleAsync(newUser, "schooladmin");
            _context.SchoolAdmins.Add(schoolAdmin);
            _context.Schools.Update(school);

            await _context.SaveChangesAsync(cancellationToken);

            var otp = await _otpService.GenerateAndSendOtpAsync(newUser.Id, request.AdminEmail, OtpPurpose.SchoolAdminEmailVerification, newUser.FullName, cancellationToken);
            var otp2 = await _otpService.GenerateAndSendOtpAsync(newUser.Id, request.Email, OtpPurpose.SchoolRegistrationEmailVerification, school.Name, cancellationToken);

            return new
            {
                school = school.Id,
                admin = newUser.Id
            };
        }

        //===================================================================||
        public async Task<string> VerifyEmailAsync(string email, string otpCode, CancellationToken cancellationToken = default)
        {
            await _otpService.VerifyOtpAsync(email, otpCode, cancellationToken);
            bool IsSchoolMail = await _context.Schools.AnyAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
            bool IsUserMail = await _context.Users.AnyAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
            if (!IsSchoolMail && !IsUserMail) { throw new InvalidOperationException("Email not associated with any school or user."); }

            if (IsSchoolMail)
            {
                var school = await _context.Schools.FirstOrDefaultAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
                if (school == null) { throw new NotFoundException("School not found."); }
                school.EmailConfirmed= true;
                _context.Schools.Update(school);
                await _context.SaveChangesAsync(cancellationToken);
                return "School email verified successfully. Proceed to verify admin email";
            }
            if (IsUserMail)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
                if (user == null) { throw new NotFoundException("User not found."); }
                user.EmailConfirmed = true;
                _context.Users.Update(user);
                await _context.SaveChangesAsync(cancellationToken);
                return "Admin email verified successfully.";
            }
            return "Email verified successfully.";
        }

        //===================================================================||
        private static void ValidateCreateRequestSchoolInformation(CreateSchoolRegistrationRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.SchoolName))
                throw new ValidationException("School name is required.");

            if (string.IsNullOrWhiteSpace(request.Address))
                throw new ValidationException("Address is required.");

            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ValidationException("School email is required.");

            if (string.IsNullOrWhiteSpace(request.AdminName))
                throw new ValidationException("Admin name is required.");

            if (string.IsNullOrWhiteSpace(request.AdminPhoneNumber))
                throw new ValidationException("Admin phone number is required.");

            if (string.IsNullOrWhiteSpace(request.AdminEmail))
                throw new ValidationException("Admin email is required.");

            if (request.Email==request.AdminEmail)
            { throw new ValidationException("Admin email and school email cannot be same"); }
        }


        //===================================================================||
        public async Task<bool> ApproveSchoolInformation(string approvalUserId, string schoolId, CancellationToken cancellationToken = default)
        {
            var school = await _context.Schools.FirstOrDefaultAsync(x => x.Id == schoolId && !x.IsDeleted, cancellationToken); 
            if (school == null) { throw new NotFoundException("School not found."); }

            if (!school.EmailConfirmed) { throw new InvalidOperationException("School email is not verified."); }

            var schoolAdmin = await _context.SchoolAdmins.Include(x => x.ApplicationUser).FirstOrDefaultAsync(x => x.SchoolId == schoolId && x.IsActive, cancellationToken);
            if (schoolAdmin == null) { throw new NotFoundException("School admin not found."); }
            if (!schoolAdmin.ApplicationUser.EmailConfirmed) { throw new InvalidOperationException("Admin email is not verified."); }

            school.Status = SchoolStatus.Active;
            school.VerifiedByUserId = approvalUserId;
            school.VerifiedAt = DateAndTime.NP;
            

            schoolAdmin.ApprovedAt= DateAndTime.NP;
            schoolAdmin.ApprovedByUserId = approvalUserId;
            schoolAdmin.ApprovedAt = DateAndTime.NP;        


            _context.Schools.Update(school);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }



        //==================================================================================================================================

        public async Task<string> ResendEmailOtpAsync(string email, CancellationToken cancellationToken = default)
        {
            bool IsSchoolMail = await _context.Schools.AnyAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
            bool IsUserMail = await _context.Users.AnyAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
            if (!IsSchoolMail && !IsUserMail) { throw new InvalidOperationException("Email not associated with any school or user."); }
            if (IsSchoolMail)
            {
                var school = await _context.Schools.FirstOrDefaultAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
                if (school == null) { throw new NotFoundException("School not found."); }
                if(school.EmailConfirmed) { throw new InvalidOperationException("School email is already verified."); }
                var otp = await _otpService.GenerateAndSendOtpAsync(school.Id, email, OtpPurpose.SchoolRegistrationEmailVerification, school.Name, cancellationToken);
                return "OTP resent to school email successfully.";
            }
            if (IsUserMail)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email && !x.IsDeleted, cancellationToken);
                if (user == null) { throw new NotFoundException("User not found."); }
                if (user.EmailConfirmed) { throw new InvalidOperationException("Admin email is already verified."); }
                var otp = await _otpService.GenerateAndSendOtpAsync(user.Id, email, OtpPurpose.SchoolAdminEmailVerification, user.FullName, cancellationToken);
                return "OTP resent to admin email successfully.";
            }
            return "OTP resent successfully.";
        }


        //==================================================================================================================================


        public async Task<SchoolRegistrationStatusDto> GetRegistrationStatusAsync(string adminPhoneNo, CancellationToken cancellationToken = default)
        {

            var adminUser = await _context.Users.FirstOrDefaultAsync(x => x.PhoneNumber == adminPhoneNo && !x.IsDeleted, cancellationToken);
            if (adminUser == null) { throw new NotFoundException("Admin not found."); }

            var admin = await _context.SchoolAdmins.FirstOrDefaultAsync(x => x.ApplicationUserId == adminUser.Id && x.IsActive, cancellationToken);
            if (admin == null) { throw new NotFoundException("School admin not found."); }

            var school= await _context.Schools.FirstOrDefaultAsync(x => x.Id == admin.SchoolId && !x.IsDeleted, cancellationToken);
            if (school == null) { throw new NotFoundException("School not found."); }

            return new SchoolRegistrationStatusDto
            {
                SchoolPublicId = school.PublicId,
                SchoolName = school.Name,
                Status = school.Status,
                VerifiedAt = school.VerifiedAt
            };
        }























        }
}