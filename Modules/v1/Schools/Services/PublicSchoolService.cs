using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Schools.Services
{
    public class PublicSchoolService
    {
        private readonly ApplicationDbContext _context;

        public PublicSchoolService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SchoolDirectoryItemDto>> GetDirectoryAsync(SchoolDirectoryQueryDto query, CancellationToken cancellationToken = default)
        {
            query ??= new SchoolDirectoryQueryDto();
            var page = query.Page <= 0 ? 1 : query.Page;
            var pageSize = query.PageSize <= 0 ? 20 : query.PageSize;

            var schools = _context.Schools.AsNoTracking()
                .Where(x => !x.IsDeleted && x.Status == SchoolStatus.Active);

            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                var name = query.Name.Trim();
                schools = schools.Where(x => x.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(query.CountryId))
            {
                var countryId = query.CountryId.Trim();
                schools = schools.Where(x => x.CountryId == countryId);
            }

            if (!string.IsNullOrWhiteSpace(query.StateQuery))
            {
                var state = query.StateQuery.Trim();
                schools = schools.Where(x => x.State != null && x.State.Name.Contains(state));
            }

            if (!string.IsNullOrWhiteSpace(query.CityQuery))
            {
                var city = query.CityQuery.Trim();
                schools = schools.Where(x => x.City != null && x.City.Name.Contains(city));
            }

            return await schools
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new SchoolDirectoryItemDto
                {
                    SchoolPublicId = x.PublicId,
                    Name = x.Name,
                    City = x.City != null ? x.City.Name : string.Empty,
                    LogoFileId = x.LogoFileId
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<PublicSchoolDetailDto> GetPublicSchoolDetailAsync(string schoolPublicId, CancellationToken cancellationToken = default)
        {
            var school = await _context.Schools.AsNoTracking()
                .Where(x => x.PublicId == schoolPublicId && !x.IsDeleted && x.Status == SchoolStatus.Active)
                .Select(x => new PublicSchoolDetailDto
                {
                    SchoolPublicId = x.PublicId,
                    Name = x.Name,
                    City = x.City != null ? x.City.Name : string.Empty,
                    LogoFileId = x.LogoFileId,
                    PublicNotices = _context.Notices.AsNoTracking()
                        .Where(n => n.SchoolId == x.Id
                                 && !n.IsDeleted
                                 && n.IsPublished
                                 && n.VisibilityType == Notices.Models.Enums.VisibilityType.Public
                                 && (!n.PublishAt.HasValue || n.PublishAt <= DateAndTime.NP)
                                 && (!n.ExpireAt.HasValue || n.ExpireAt >= DateAndTime.NP))
                        .OrderByDescending(n => n.PublishedAt)
                        .Take(20)
                        .Select(n => new PublicSchoolNoticeDto
                        {
                            NoticeId = n.Id,
                            Title = n.Title,
                            Body = n.Body,
                            PublishedAtUtc = n.PublishedAt
                        }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (school == null) throw new NotFoundException("School not found.");
            return school;
        }

        public async Task<List<PublicSchoolNoticeDto>> GetPublicNoticesAsync(string schoolPublicId, CancellationToken cancellationToken = default)
        {
            var schoolId = await _context.Schools.AsNoTracking()
                .Where(x => x.PublicId == schoolPublicId && !x.IsDeleted && x.Status == SchoolStatus.Active)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(schoolId)) throw new NotFoundException("School not found.");

            return await _context.Notices.AsNoTracking()
                .Where(n => n.SchoolId == schoolId
                         && !n.IsDeleted
                         && n.IsPublished
                         && n.VisibilityType == Notices.Models.Enums.VisibilityType.Public
                         && (!n.PublishAt.HasValue || n.PublishAt <= DateAndTime.NP)
                         && (!n.ExpireAt.HasValue || n.ExpireAt >= DateAndTime.NP))
                .OrderByDescending(n => n.PublishedAt)
                .Select(n => new PublicSchoolNoticeDto
                {
                    NoticeId = n.Id,
                    Title = n.Title,
                    Body = n.Body,
                    PublishedAtUtc = n.PublishedAt
                })
                .ToListAsync(cancellationToken);
        }
    }
}
