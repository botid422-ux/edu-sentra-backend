using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Entities;
using SchoolManagement.Modules.v1.Schools.Models.Enums;
using SchoolManagement.Modules.v1.Students.Models.Dtos;

namespace SchoolManagement.Modules.v1.Schools.Services
{
    public class SchoolService
    {
        private readonly ApplicationDbContext _context;

        public SchoolService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ActiveSchoolForStudentRegistrationDto>> GetActiveSchoolsForRegistrationAsync(SchoolListQueryDto query, CancellationToken cancellationToken = default)
        {
            query ??= new SchoolListQueryDto();

            var page = query.Page <= 0 ? 1 : query.Page;
            var pageSize = query.PageSize <= 0 ? 20 : query.PageSize;

            var schoolsQuery = _context.Schools.AsNoTracking().Where(x => !x.IsDeleted && x.Status == SchoolStatus.Active);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.Name.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(query.CountryId))
            {
                var countryId = query.CountryId.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.CountryId == countryId);
            }

            if (!string.IsNullOrWhiteSpace(query.StateId))
            {
                var stateId = query.StateId.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.StateId == stateId);
            }

            if (!string.IsNullOrWhiteSpace(query.CityId))
            {
                var cityId = query.CityId.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.CityId == cityId);
            }

            return await schoolsQuery.OrderBy(x => x.Name)
                                    .Skip((page - 1) * pageSize)
                                    .Take(pageSize)
                                    .Select(x => new ActiveSchoolForStudentRegistrationDto
                                    {
                                        SchoolPublicId = x.PublicId,
                                        SchoolName = x.Name
                                    })
                                    .ToListAsync(cancellationToken);
        }

        public async Task<List<SchoolListItemDto>> GetSchoolsAsync(SchoolListQueryDto query, CancellationToken cancellationToken = default)
        {
            query ??= new SchoolListQueryDto();

            var page = query.Page <= 0 ? 1 : query.Page;
            var pageSize = query.PageSize <= 0 ? 20 : query.PageSize;

            var schoolsQuery = _context.Schools.AsNoTracking().Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.Name.Contains(search) || (x.SchoolCode != null && x.SchoolCode.Contains(search)) || (x.PhoneNumber != null && x.PhoneNumber.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(query.CountryId))
            {
                var countryId = query.CountryId.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.CountryId == countryId);
            }

            if (!string.IsNullOrWhiteSpace(query.StateId))
            {
                var stateId = query.StateId.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.StateId == stateId);
            }

            if (!string.IsNullOrWhiteSpace(query.CityId))
            {
                var cityId = query.CityId.Trim();
                schoolsQuery = schoolsQuery.Where(x => x.CityId == cityId);
            }

            return await schoolsQuery
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new SchoolListItemDto
                {
                    SchoolId = x.Id,
                    SchoolPublicId = x.PublicId,
                    Name = x.Name,
                    SchoolCode = x.SchoolCode ?? string.Empty,
                    PhoneNumber = x.PhoneNumber ?? string.Empty,
                    Email = x.Email,
                    CityName = x.City != null ? x.City.Name : string.Empty,
                    Status = x.Status
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<SchoolDetailDto> GetByIdAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            var school = await _context.Schools.AsNoTracking()
                .Where(x => x.Id == schoolId && !x.IsDeleted)
                .Select(x => new SchoolDetailDto
                {
                    SchoolId = x.Id,
                    SchoolPublicId = x.PublicId,
                    SchoolCode = x.SchoolCode ?? string.Empty,
                    Name = x.Name,
                    Address = x.Address,
                    PhoneNumber = x.PhoneNumber ?? string.Empty,
                    Email = x.Email,
                    EstablishedDate = x.EstablishedDate,
                    CountryId = x.CountryId ?? string.Empty,
                    StateId = x.StateId ?? string.Empty,
                    CityId = x.CityId ?? string.Empty,
                    AcademicDetails = x.AcademicDetails,
                    GradeRangeFrom = x.GradeRangeFrom,
                    GradeRangeTo = x.GradeRangeTo,
                    LogoFileId = x.LogoFileId,
                    Status = x.Status,
                    StudentBorrowLimit = x.StudentBorrowLimit,
                    TeacherBorrowLimit = x.TeacherBorrowLimit
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (school == null) throw new NotFoundException("School not found.");
            return school;
        }

        public async Task<SchoolDetailDto> GetByPublicIdAsync(string schoolPublicId, CancellationToken cancellationToken = default)
        {
            var schoolId = await _context.Schools.AsNoTracking()
                .Where(x => x.PublicId == schoolPublicId && !x.IsDeleted)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(schoolId)) throw new NotFoundException("School not found.");

            return await GetByIdAsync(schoolId, cancellationToken);
        }

        public async Task<SchoolDetailDto> UpdateProfileAsync(string schoolId, UpdateSchoolProfileRequestDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            var school = await _context.Schools.FirstOrDefaultAsync(x => x.Id == schoolId && !x.IsDeleted, cancellationToken);
            if (school == null) throw new NotFoundException("School not found.");

            school.Name = request.Name.Trim();
            school.Address = request.Address.Trim();
            school.PhoneNumber = request.PhoneNumber.Trim();
            school.Email = request.Email?.Trim();
            school.EstablishedDate = request.EstablishedDate;
            school.AcademicDetails = request.AcademicDetails?.Trim();
            school.GradeRangeFrom = request.GradeRangeFrom?.Trim();
            school.GradeRangeTo = request.GradeRangeTo?.Trim();
            school.LogoFileId = request.LogoFileId;
            school.UpdatedByUserId = actorUserId;
            school.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);
            return await GetByIdAsync(schoolId, cancellationToken);
        }

        public async Task<SchoolSettingsDto> GetSettingsAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            var settings = await _context.Schools.AsNoTracking()
                .Where(x => x.Id == schoolId && !x.IsDeleted)
                .Select(x => new SchoolSettingsDto
                {
                    StudentBorrowLimit = x.StudentBorrowLimit,
                    TeacherBorrowLimit = x.TeacherBorrowLimit
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (settings == null) throw new NotFoundException("School not found.");
            return settings;
        }

        public async Task<SchoolSettingsDto> UpdateSettingsAsync(string schoolId, UpdateSchoolSettingsRequestDto request, string actorUserId, CancellationToken cancellationToken = default)
        {
            if (request.StudentBorrowLimit < 0 || request.TeacherBorrowLimit < 0)
                throw new ConflictException("Borrow limits cannot be negative.");

            var school = await _context.Schools.FirstOrDefaultAsync(x => x.Id == schoolId && !x.IsDeleted, cancellationToken);
            if (school == null) throw new NotFoundException("School not found.");

            school.StudentBorrowLimit = request.StudentBorrowLimit;
            school.TeacherBorrowLimit = request.TeacherBorrowLimit;
            school.UpdatedByUserId = actorUserId;
            school.UpdatedAt = DateAndTime.NP;

            await _context.SaveChangesAsync(cancellationToken);

            return new SchoolSettingsDto
            {
                StudentBorrowLimit = school.StudentBorrowLimit,
                TeacherBorrowLimit = school.TeacherBorrowLimit
            };
        }

        public Task<bool> ValidateSchoolOwnershipAsync(string schoolId, CancellationToken cancellationToken = default)
        {
            return _context.Schools.AsNoTracking().AnyAsync(x => x.Id == schoolId && !x.IsDeleted, cancellationToken);
        }













































    }
}
