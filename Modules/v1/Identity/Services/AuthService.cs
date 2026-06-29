using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Infrastructure.Services.Jwt;
using SchoolManagement.Modules.v1.Guardians.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Dtos;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Enums;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Students.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Entities;

namespace SchoolManagement.Modules.v1.Identity.Services
{
    public class AuthService
    {
        private const string SuperAdminRole = "superadmin";
        private const string SchoolAdminRole = "schooladmin";
        private const string TeacherRole = "teacher";
        private const string StudentRole = "student";
        private const string GuardianRole = "guardian";
        private const string LibrarianRole = "librarian";
        private const string HeadTeacherRole = "headteacher";

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtTokenService _jwtTokenService;
        private readonly OtpService _otpService;    

        public AuthService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, JwtTokenService jwtTokenService, OtpService otpService)
        {
            _context = context;
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
            _otpService=otpService;
        }

        public async Task<bool> IsUserLinkedToSchoolAsync(string userId, string schoolId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted, cancellationToken);
            if (user == null) { throw new NotFoundException("User not found."); }
            //It Retrives all the role contexts for the user and checks if any of them
            //are associated with the specified school ID. This is used to determine if
            //the user has any role that grants them access to that particular school's
            //resources or functionalities within the system.
            var roleContexts = await ResolveRoleContextsAsync(user, cancellationToken);
            return roleContexts.Any(rc => rc.SchoolId == schoolId);
        }

        //=============================================================================================================================
        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.PhoneNumber) ||
                string.IsNullOrWhiteSpace(request.Password))
            { throw new ValidationException("Phone number and password are required."); }

            var normalizedPhoneNumber = request.PhoneNumber.Trim();
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == normalizedPhoneNumber && !x.IsDeleted, cancellationToken);

            if (user == null) { throw new ValidationException("Invalid phone number or password."); }
            if (await _userManager.IsLockedOutAsync(user)) { throw new ForbiddenException("Your account is temporarily locked. Please try again later."); }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                await _userManager.AccessFailedAsync(user);
                throw new ValidationException("Invalid phone number or password.");
            }

            await _userManager.ResetAccessFailedCountAsync(user);

            var roleContexts = await ResolveRoleContextsAsync(user, cancellationToken);
            if (roleContexts.Count == 0)
            {
                throw new ForbiddenException("No active role is available for this account.");
            }

            if (roleContexts.Count == 1)
            {
                return await IssueLoginResponseForRoleAsync(
                    user,
                    roleContexts[0],
                    ipAddress,
                    userAgent,
                    cancellationToken);
            }

            var temporaryToken = _jwtTokenService.GenerateRoleSelectionToken(user);

            return new LoginResponseDto
            {
                RequiresRoleSelection = true,
                TemporaryToken = temporaryToken,
                TemporaryTokenExpiresInSeconds = 300,
                Roles = roleContexts
                    .Select(x => new RoleOptionDto
                    {
                        RoleType = x.RoleName,
                        SchoolId = x.SchoolId,
                        SchoolName = x.SchoolName
                    })
                    .ToList()
            };
        }

        //=============================================================================================================================
        public async Task<TokenResponseDto> SelectRoleAsync(SelectRoleRequestDto request, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.TemporaryToken)) { throw new ValidationException("Temporary token is required."); }

            if (string.IsNullOrWhiteSpace(request.RoleType.ToString())) { throw new ValidationException("Role is required."); }

            var principal = _jwtTokenService.GetPrincipalFromRoleSelectionToken(request.TemporaryToken);
            var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId)) { throw new ForbiddenException("Invalid temporary token."); }

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted, cancellationToken);

            if (user == null) { throw new NotFoundException("User not found."); }

            var roleContexts = await ResolveRoleContextsAsync(user, cancellationToken);
            var selectedRole = roleContexts.FirstOrDefault(x => x.RoleName == request.RoleType);

            if (selectedRole == null) { throw new ForbiddenException("Selected role is not available for this account."); }

            return await IssueTokenPairAsync(
                user,
                selectedRole,
                ipAddress,
                userAgent,
                cancellationToken);
        }

        //=============================================================================================================================
        public async Task<TokenResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, string? ipAddress = null, string? userAgent = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken)) { throw new ValidationException("Refresh token is required."); }

            var tokenHash = HashToken(request.RefreshToken);
            var refreshToken = await _context.RefreshTokens
                                                            .Include(x => x.ApplicationUser)
                                                            .FirstOrDefaultAsync(
                                                                x => x.TokenHash == tokenHash &&
                                                                     x.RevokedAt == null,
                                                                cancellationToken);

            if (refreshToken == null) { throw new ForbiddenException("Invalid refresh token."); }

            if (refreshToken.ExpiresAt <= DateAndTime.NP) { throw new ForbiddenException("Refresh token has expired."); }

            if (refreshToken.ApplicationUser == null || refreshToken.ApplicationUser.IsDeleted) { throw new ForbiddenException("User is no longer active."); }

            var roleContext = new RoleContext(
                                                refreshToken.RoleType,
                                                refreshToken.SchoolId,
                                                refreshToken.SchoolName);

            refreshToken.RevokedAt = DateAndTime.NP;
            refreshToken.RevokedByIpAddress = ipAddress;
            refreshToken.UpdatedAt = DateAndTime.NP;
            refreshToken.UpdatedByUserId = refreshToken.ApplicationUserId;
            await _context.SaveChangesAsync(cancellationToken);

            return await IssueTokenPairAsync(
                                                refreshToken.ApplicationUser,
                                                roleContext,
                                                ipAddress,
                                                userAgent,
                                                cancellationToken);
        }

        //=============================================================================================================================
        public async Task LogoutAsync(LogoutRequestDto request,string? ipAddress = null, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken)) { throw new ValidationException("Refresh token is required."); }

            var tokenHash = HashToken(request.RefreshToken);

            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(
                    x => x.TokenHash == tokenHash &&
                         x.RevokedAt == null,
                    cancellationToken);

            if (refreshToken == null) { return; }

            refreshToken.RevokedAt = DateAndTime.NP;
            refreshToken.RevokedByIpAddress = ipAddress;
            refreshToken.UpdatedAt = DateAndTime.NP;
            refreshToken.UpdatedByUserId = refreshToken.ApplicationUserId;

            await _context.SaveChangesAsync(cancellationToken);
        }

        //=============================================================================================================================
        private async Task<LoginResponseDto> IssueLoginResponseForRoleAsync(ApplicationUser user, RoleContext roleContext, string? ipAddress, string? userAgent, CancellationToken cancellationToken)
        {
            var tokenResponse = await IssueTokenPairAsync(
                                                        user,
                                                        roleContext,
                                                        ipAddress,
                                                        userAgent,
                                                        cancellationToken);

            return new LoginResponseDto
            {
                RequiresRoleSelection = false,
                Tokens = tokenResponse,
                Roles =
                [
                    new RoleOptionDto
                    {
                        RoleType = roleContext.RoleName,
                        SchoolId = roleContext.SchoolId,
                        SchoolName = roleContext.SchoolName
                    }
                ]
            };
        }

        //=============================================================================================================================
        private async Task<TokenResponseDto> IssueTokenPairAsync(ApplicationUser user, RoleContext roleContext, string? ipAddress, string? userAgent, CancellationToken cancellationToken)
        {
            var accessToken = _jwtTokenService.GenerateAccessToken(user, roleContext.RoleName.ToString(), roleContext.SchoolId, roleContext.SchoolName);
            var rawRefreshToken = _jwtTokenService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                ApplicationUserId = user.Id,
                TokenHash = HashToken(rawRefreshToken),
                ExpiresAt = DateAndTime.NP.AddDays(7),
                CreatedByIpAddress = ipAddress,
                UserAgent = userAgent,
                RoleType = roleContext.RoleName,
                SchoolId = roleContext.SchoolId,
                SchoolName = roleContext.SchoolName,
                CreatedByUserId = user.Id
            };

            _context.RefreshTokens.Add(refreshToken);

            user.LastLoginAt = DateAndTime.NP;
            await _context.SaveChangesAsync(cancellationToken);

            return new TokenResponseDto
            {
                AccessToken = accessToken.Token,
                AccessTokenExpiresAt = accessToken.ExpiresAt,
                RefreshToken = rawRefreshToken,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                RoleType = roleContext.RoleName,
                SchoolId = roleContext.SchoolId,
                SchoolName = roleContext.SchoolName
            };
        }

        //=============================================================================================================================
        private async Task<List<RoleContext>> ResolveRoleContextsAsync(ApplicationUser user, CancellationToken cancellationToken) 
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            var roleContexts = new List<RoleContext>();

            if (userRoles.Contains(SuperAdminRole))
            { roleContexts.Add(new RoleContext(UserRoleType.superadmin,null,null)); }

            if (userRoles.Contains(SchoolAdminRole))
            {
                var schoolAdmins = await _context.SchoolAdmins.AsNoTracking()
                                                                .Include(x => x.School)
                                                                .Where(x =>
                                                                    x.ApplicationUserId == user.Id &&
                                                                    x.IsActive &&
                                                                    x.School != null &&
                                                                    !x.School.IsDeleted)
                                                                .ToListAsync(cancellationToken);

                roleContexts.AddRange(schoolAdmins.Select(x =>new RoleContext(Enum.TryParse<UserRoleType>(SchoolAdminRole, true, out var role) ? role : default, x.SchoolId, x.School!.Name))); //This line creates a new RoleContext for each school admin role the user has, associating it with the corresponding school ID and name. It uses Enum.TryParse to convert the role name string to the UserRoleType enum value, ensuring that the role is correctly identified in the system.
            }

            if (userRoles.Contains(TeacherRole) ||  userRoles.Contains(HeadTeacherRole) || userRoles.Contains(LibrarianRole))
            {
                var teachers = await _context.Teachers.AsNoTracking()
                                                        .Include(x => x.School)
                                                        .Where(x =>
                                                            x.ApplicationUserId == user.Id &&
                                                            x.IsActive &&
                                                            x.School != null &&
                                                            !x.School.IsDeleted)
                                                        .ToListAsync(cancellationToken);

                foreach (var teacher in teachers)
                {
                    if (userRoles.Contains(TeacherRole))
                    {
                        roleContexts.Add(new RoleContext(Enum.TryParse<UserRoleType>(TeacherRole, true, out var role) ? role : default, teacher.SchoolId, teacher.School!.Name));
                    }

                    if (userRoles.Contains(HeadTeacherRole))
                    {
                        roleContexts.Add(new RoleContext(Enum.TryParse<UserRoleType>(HeadTeacherRole, true, out var role) ? role : default, teacher.SchoolId, teacher.School!.Name));
                    }

                    if (userRoles.Contains(LibrarianRole))
                    {
                        roleContexts.Add(new RoleContext(Enum.TryParse<UserRoleType>(LibrarianRole, true, out var role) ? role : default, teacher.SchoolId, teacher.School!.Name));
                    }
                }
            }

            if (userRoles.Contains(StudentRole))
            {
                var students = await _context.Students.AsNoTracking()
                                                        .Include(x => x.School)
                                                        .Where(x =>
                                                            x.ApplicationUserId == user.Id &&
                                                            x.IsActive &&
                                                            x.School != null &&
                                                            !x.School.IsDeleted)
                                                        .ToListAsync(cancellationToken);

                roleContexts.AddRange(students.Select(x => new RoleContext(Enum.TryParse<UserRoleType>(StudentRole, true, out var role) ? role : default, x.SchoolId, x.School!.Name)));
            }

            if (userRoles.Contains(GuardianRole))
            {
                var guardians = await _context.Guardians.AsNoTracking()
                                                        .Include(x => x.School)
                                                        .Where(x =>
                                                            x.ApplicationUserId == user.Id &&
                                                            x.IsActive &&
                                                            x.School != null &&
                                                            !x.School.IsDeleted)
                                                        .ToListAsync(cancellationToken);

                roleContexts.AddRange(guardians.Select(x => new RoleContext(Enum.TryParse<UserRoleType>(GuardianRole, true, out var role) ? role : default, x.SchoolId, x.School!.Name)));
            }

            return roleContexts.GroupBy(x => new { x.RoleName, x.SchoolId })
                                .Select(x => x.First())
                                .ToList();
        }

        //=============================================================================================================================
        private static string HashToken(string rawToken)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
            return Convert.ToHexString(bytes);
        }

        //=============================================================================================================================
        private sealed record RoleContext(UserRoleType RoleName, string? SchoolId, string? SchoolName); //It is a private record used internally to represent the combination of a user's role and associated school context. It contains the role type, school ID, and school name.


        //=============================================================================================================================
        public async Task<string> InitiateForgotPassword(ForgotPasswordRequestDto req, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == req.PhoneNumber && !x.IsDeleted);
            if (user == null) { throw new BadHttpRequestException("User is not registered with this number."); }


            if (user.Email == null) { throw new BadHttpRequestException("No email associated with this account. Please contact support."); }
            
            await _otpService.GenerateAndSendOtpAsync(user.Id,user.Email, OtpPurpose.ForgotPassword,user.FullName,cancellationToken);

            return "Please check your email for the OTP to reset your password. If you don't receive it within a few minutes, Please Try Again.";

        }

        //============================================================================================================================
        public async Task<OtpVerifiedResponseDto> VerifyForgotPasswordRequestAsync(VerifyForgotPasswordRequestDto req, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == req.PhoneNumber && !x.IsDeleted);
            if (user == null) { throw new BadHttpRequestException("User is not registered with this number."); }
            if(user.Email == null) { throw new BadHttpRequestException("No email associated with this account. Please contact support."); }
            await _otpService.VerifyOtpAsync(user.Email, req.OtpCode,cancellationToken);            

            var passwordResetToken =await _userManager.GeneratePasswordResetTokenAsync(user);
            return new OtpVerifiedResponseDto
            {
                PhoneNumber = user.PhoneNumber??user.Email,
                passwordResetToken = passwordResetToken
            };      
        }
        //=============================================================================================================================

        public async Task ResetPasswordAsync(ResetPasswordRequestDto req, CancellationToken cancellationToken)
        {
            if (req.PasswordResetToken == null || req.NewPassword==null || req.PhoneNumber==null) { throw new BadHttpRequestException("Invalid Data"); }
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == req.PhoneNumber && !x.IsDeleted);
            if (user == null) { throw new BadHttpRequestException("User is not registered with this number."); }
                      
            var resetPassResult = await _userManager.ResetPasswordAsync(user, req.PasswordResetToken, req.NewPassword);
            if (!resetPassResult.Succeeded)
            {
                var errors = string.Join("; ", resetPassResult.Errors.Select(e => e.Description));
                throw new BadHttpRequestException($"Failed to reset password: {errors}");
            }
        }

        //=============================================================================================================================
        // In AuthService.cs - add after line 348
        public async Task<List<string>> GetUserSchoolIdsAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId && !x.IsDeleted, cancellationToken);
            if (user == null) throw new NotFoundException("User not found.");

            var roleContexts = await ResolveRoleContextsAsync(user, cancellationToken);
            return roleContexts.Where(x => x.SchoolId != null).Select(x => x.SchoolId!).Distinct().ToList();
        }
        //=============================================================================================================================




















    }
}