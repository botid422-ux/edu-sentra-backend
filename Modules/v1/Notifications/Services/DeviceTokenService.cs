using Microsoft.EntityFrameworkCore;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Notifications.Models.Dtos;
using SchoolManagement.Modules.v1.Notifications.Models.Entities;

namespace SchoolManagement.Modules.v1.Notifications.Services
{
    public class DeviceTokenService
    {
        private readonly ApplicationDbContext _context;

        public DeviceTokenService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        /// <summary>
        /// Registers or updates a device token for push notifications.
        /// </summary>
        public async Task<DeviceTokenDto> RegisterAsync(string userId, RegisterDeviceTokenDto request, CancellationToken cancellationToken = default)
        {
            var existing = await _context.UserDeviceTokens
                .FirstOrDefaultAsync(t => t.ApplicationUserId == userId && t.DeviceToken == request.DeviceToken, cancellationToken);

            if (existing != null)
            {
                existing.IsActive = true;
                existing.LastSeenAt = DateAndTime.NP;
                existing.UpdatedAt = DateAndTime.NP;

                await _context.SaveChangesAsync(cancellationToken);
                return MapDto(existing);
            }

            var entity = new UserDeviceToken
            {
                Id = Guid.NewGuid().ToString(),
                ApplicationUserId = userId,
                DevicePlatform = request.DevicePlatform,
                DeviceToken = request.DeviceToken,
                IsActive = true,
                LastSeenAt = DateAndTime.NP,
                CreatedByUserId = userId
            };

            _context.UserDeviceTokens.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return MapDto(entity);
        }

        //=======================
        /// <summary>
        /// Gets all active device tokens for a user.
        /// </summary>
        public async Task<List<DeviceTokenDto>> GetMyTokensAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _context.UserDeviceTokens.AsNoTracking()
                .Where(t => t.ApplicationUserId == userId && t.IsActive)
                .Select(t => MapDto(t))
                .ToListAsync(cancellationToken);
        }

        //=======================
        /// <summary>
        /// Deactivates a device token (logout from device).
        /// </summary>
        public async Task<bool> DeactivateAsync(string deviceTokenId, string userId, CancellationToken cancellationToken = default)
        {
            var token = await _context.UserDeviceTokens
                .FirstOrDefaultAsync(t => t.Id == deviceTokenId && t.ApplicationUserId == userId, cancellationToken);

            if (token == null) return false;

            token.IsActive = false;
            token.UpdatedAt = DateAndTime.NP;
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        //=======================
        private static DeviceTokenDto MapDto(UserDeviceToken t)
        {
            return new DeviceTokenDto
            {
                DeviceTokenId = t.Id,
                ApplicationUserId = t.ApplicationUserId,
                DevicePlatform = t.DevicePlatform,
                Token = t.DeviceToken,
                IsActive = t.IsActive,
                LastSeenAt = t.LastSeenAt
            };
        }
    }
}
