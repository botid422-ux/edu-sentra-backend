using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Infrastructure.Services.Email;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace SchoolManagement.Modules.v1.Identity.Services
{
    public class OtpService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public OtpService(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        //========================================================================================================================================||
        public async Task<EmailOtp> GenerateAndSendOtpAsync(string applicationUserId, string email, OtpPurpose purpose, string receiverName, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(applicationUserId)) throw new ValidationException("Application user id is required.");

            if (string.IsNullOrWhiteSpace(email)) throw new ValidationException("Email is required.");

            ExpireActiveOtps(applicationUserId, email, purpose);

            var otpCode = GenerateOtpCode();

            var otp = new EmailOtp
            {
                ApplicationUserId = applicationUserId,
                Email = email.Trim(),
                Purpose = purpose,
                CodeHash = HashOtp(otpCode),
                SentAt = DateAndTime.NP,
                ExpiresAt = DateAndTime.NP.AddMinutes(10),
                AttemptCount = 0,
                IsUsed = false
            };

            _context.EmailOtps.Add(otp);
            await _context.SaveChangesAsync(cancellationToken);

            var body = BuildOtpEmailBody(receiverName, otpCode,purpose.ToString());
            await _emailService.SendEmailAsync(email, purpose.ToString(), body);
            return otp;
        }

        //========================================================================================================================================||
        public async Task VerifyOtpAsync(string email, string otpCode, CancellationToken cancellationToken = default)
        {
            //if (string.IsNullOrWhiteSpace(applicationUserId)) { throw new ValidationException("Application user id is required."); }

            if (string.IsNullOrWhiteSpace(email)) { throw new ValidationException("Email is required."); }

            if (string.IsNullOrWhiteSpace(otpCode)) { throw new ValidationException("OTP code is required."); }

            var otp = await _context.EmailOtps.Where(x =>
                                                     x.Email == email &&
                                                     !x.IsUsed)
                                               .OrderByDescending(x => x.CreatedAt)
                                               .FirstOrDefaultAsync(cancellationToken);

            if (otp == null) { throw new NotFoundException("OTP not found."); }
            if (otp.ExpiresAt < DateAndTime.NP) { throw new ValidationException("OTP has expired."); }
            if (otp.IsUsed) { throw new ValidationException("OTP has already been used."); }
         

            otp.AttemptCount += 1;

            if (!VerifyOtpHash(otpCode, otp.CodeHash))
            {
                await _context.SaveChangesAsync(cancellationToken);
                throw new ValidationException("Invalid OTP.");
            }

            otp.IsUsed = true;
            otp.VerifiedAt = DateAndTime.NP;
            await _context.SaveChangesAsync(cancellationToken);
        }

        //========================================================================================================================================||
        public async Task ResendOtpAsync(string applicationUserId, string email, OtpPurpose purpose, string receiverName, string subject, CancellationToken cancellationToken = default)
        {
            await GenerateAndSendOtpAsync(applicationUserId, email, purpose, receiverName, cancellationToken);
        }

        //========================================================================================================================================||
        public async Task<bool> IsOtpVerifiedAsync(string applicationUserId, string email, OtpPurpose purpose, CancellationToken cancellationToken = default)
        {
            return await _context.EmailOtps.AnyAsync(x =>
                                                        x.ApplicationUserId == applicationUserId &&
                                                        x.Email == email &&
                                                        x.Purpose == purpose &&
                                                        x.IsUsed &&
                                                        x.VerifiedAt != null,
                                                        cancellationToken);
        }

        //========================================================================================================================================||
        public async Task<EmailOtp?> GetLatestOtpAsync(string applicationUserId, string email, OtpPurpose purpose, CancellationToken cancellationToken = default)
        {
            return await _context.EmailOtps.Where(x =>
                                                x.ApplicationUserId == applicationUserId &&
                                                x.Email == email &&
                                                x.Purpose == purpose)
                                            .OrderByDescending(x => x.CreatedAt)
                                            .FirstOrDefaultAsync(cancellationToken);
        }

        //========================================================================================================================================||
        private void ExpireActiveOtps(string applicationUserId, string email, OtpPurpose purpose)
        {
            var activeOtps = _context.EmailOtps.Where(x =>
                                                    x.ApplicationUserId == applicationUserId &&
                                                    x.Email == email &&
                                                    x.Purpose == purpose &&
                                                    !x.IsUsed)
                                                .ToList();

            foreach (var otp in activeOtps)
            {
                otp.ExpiresAt = DateAndTime.NP;
            }
        }

        //========================================================================================================================================||
        private static string GenerateOtpCode()
        {
            return RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        }

        //========================================================================================================================================||
        private static string HashOtp(string otpCode)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otpCode));
            return Convert.ToHexString(bytes);
        }

        //========================================================================================================================================||
        private static bool VerifyOtpHash(string otpCode, string codeHash)
        {
            return HashOtp(otpCode) == codeHash;
        }

        //========================================================================================================================================||
        private static string BuildOtpEmailBody(string name, string otpCode, string purpose)
        {
            return $@"
                    <div style='font-family: Arial, sans-serif; background-color:#f4f6f8; padding:20px;'>
                        <div style='max-width:500px; margin:auto; background:#ffffff; border-radius:10px; padding:30px; text-align:center; box-shadow:0 4px 10px rgba(0,0,0,0.1);'>

                            <h2 style='color:#2c3e50; margin-bottom:10px;'>🔐 Verify Your Account</h2>

                            <p style='color:#555;'>Hello <strong>{name}</strong>,</p>

                            <p style='color:#555;'>Use the OTP below to complete your {purpose} process:</p>

                            <div style='margin:25px 0;'>
                                <span style='display:inline-block; background:#4CAF50; color:#fff; font-size:28px; letter-spacing:5px; padding:15px 25px; border-radius:8px; font-weight:bold;'>
                                    {otpCode}
                                </span>
                            </div>

                            <p style='color:#999; font-size:14px;'>
                                ⏳ This OTP will expire in <strong>10 minutes</strong>.
                            </p>

                            <hr style='margin:25px 0; border:none; border-top:1px solid #eee;' />

                            <p style='color:#aaa; font-size:12px;'>
                                If you didn’t request this, you can safely ignore this email.
                            </p>

                        </div>
                    </div>";
        }

        //========================================================================================================================================||
    }
}