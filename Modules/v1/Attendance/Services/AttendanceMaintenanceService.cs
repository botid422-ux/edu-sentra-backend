using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Attendance.Models.Enums;

namespace SchoolManagement.Modules.v1.Attendance.Services
{
    public class AttendanceMaintenanceService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<AttendanceMaintenanceService> _logger;
        private readonly TimeOnly _maintenanceTime = new(23, 30, 0);

        public AttendanceMaintenanceService(IServiceProvider serviceProvider, ILogger<AttendanceMaintenanceService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AttendanceMaintenanceService started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateAndTime.NP;
                    var nowTime = TimeOnly.FromDateTime(now);

                    if (nowTime >= _maintenanceTime && nowTime <= _maintenanceTime.Add(TimeSpan.FromMinutes(5)))
                    {
                        await RunMaintenanceAsync(stoppingToken);
                    }

                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in AttendanceMaintenanceService.");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }

        public async Task RunMaintenanceAsync(CancellationToken cancellationToken = default)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var now = DateAndTime.NP;
            var today = DateOnly.FromDateTime(now);
            var nowTime = TimeOnly.FromDateTime(now);

            var expiredSessions = await context.AttendanceSessions
                .Where(x => x.Status == AttendanceSessionStatus.Open &&
                            (x.AttendanceDate < today || (x.AttendanceDate == today && x.EndTime < nowTime)))
                .ToListAsync(cancellationToken);

            foreach (var session in expiredSessions)
            {
                session.Status = AttendanceSessionStatus.Locked;
                session.LockedAt = now;
            }

            var pastSessions = await context.AttendanceSessions
                .Where(x => x.Status == AttendanceSessionStatus.Open && x.AttendanceDate < today)
                .ToListAsync(cancellationToken);

            foreach (var session in pastSessions)
            {
                var hasRecords = await context.StudentAttendanceRecords.AsNoTracking()
                    .AnyAsync(x => x.AttendanceSessionId == session.Id, cancellationToken);

                if (!hasRecords)
                {
                    session.Status = AttendanceSessionStatus.NotTaken;
                    session.LockedAt = now;
                }
            }

            await context.SaveChangesAsync(cancellationToken);

            if (expiredSessions.Count > 0 || pastSessions.Count > 0)
            {
                _logger.LogInformation("Maintenance: locked {Locked} expired, marked {Untaken} untaken sessions.",
                    expiredSessions.Count, pastSessions.Count);
            }
        }
    }
}
