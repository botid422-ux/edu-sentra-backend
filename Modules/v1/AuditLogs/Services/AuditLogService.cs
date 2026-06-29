using Microsoft.EntityFrameworkCore;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.AuditLogs.Models.Dtos;
using SchoolManagement.Modules.v1.AuditLogs.Models.Entities;

namespace SchoolManagement.Modules.v1.AuditLogs.Services
{
    public class AuditLogService
    {
        private readonly ApplicationDbContext _context;

        public AuditLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        //=======================
        public async Task<List<AuditLogDto>> GetLogsAsync(AuditLogQueryDto query, CancellationToken cancellationToken = default)
        {
            query ??= new AuditLogQueryDto();
            var page = query.Page <= 0 ? 1 : query.Page;
            var pageSize = query.PageSize <= 0 ? 20 : query.PageSize;

            var logs = _context.AuditLogs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.SchoolId)) logs = logs.Where(x => x.SchoolId == query.SchoolId);
            if (!string.IsNullOrWhiteSpace(query.EntityName)) logs = logs.Where(x => x.EntityName == query.EntityName);
            if (!string.IsNullOrWhiteSpace(query.EntityId)) logs = logs.Where(x => x.EntityId == query.EntityId);
            if (query.ActionType.HasValue) logs = logs.Where(x => x.ActionType == query.ActionType.Value);
            if (query.From.HasValue) logs = logs.Where(x => x.CreatedAt >= query.From.Value);
            if (query.To.HasValue) logs = logs.Where(x => x.CreatedAt <= query.To.Value);

            return await logs
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AuditLogDto
                {
                    AuditLogId = x.Id,
                    SchoolId = x.SchoolId,
                    ActorUserId = x.ActorUserId,
                    ActorRoleName = x.ActorRoleName,
                    EntityName = x.EntityName,
                    EntityId = x.EntityId,
                    ActionType = x.ActionType,
                    OldValuesJson = x.OldValuesJson,
                    NewValuesJson = x.NewValuesJson,
                    IpAddress = x.IpAddress,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(cancellationToken);
        }

        //=======================
        public async Task<AuditLogDto?> GetByIdAsync(string auditLogId, CancellationToken cancellationToken = default)
        {
            return await _context.AuditLogs.AsNoTracking()
                .Where(x => x.Id == auditLogId)
                .Select(x => new AuditLogDto
                {
                    AuditLogId = x.Id,
                    SchoolId = x.SchoolId,
                    ActorUserId = x.ActorUserId,
                    ActorRoleName = x.ActorRoleName,
                    EntityName = x.EntityName,
                    EntityId = x.EntityId,
                    ActionType = x.ActionType,
                    OldValuesJson = x.OldValuesJson,
                    NewValuesJson = x.NewValuesJson,
                    IpAddress = x.IpAddress,
                    CreatedAt = x.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        //=======================
        public async Task<AuditLogDto> CreateAsync(CreateAuditLogDto request, CancellationToken cancellationToken = default)
        {
            var entity = new AuditLog
            {
                Id = Guid.NewGuid().ToString(),
                SchoolId = request.SchoolId,
                ActorUserId = request.ActorUserId,
                ActorRoleName = request.ActorRoleName,
                EntityName = request.EntityName,
                EntityId = request.EntityId,
                ActionType = request.ActionType,
                OldValuesJson = request.OldValuesJson,
                NewValuesJson = request.NewValuesJson,
                IpAddress = request.IpAddress,
                CreatedByUserId = request.ActorUserId
            };

            _context.AuditLogs.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return (await GetByIdAsync(entity.Id, cancellationToken))!;
        }
    }
}
