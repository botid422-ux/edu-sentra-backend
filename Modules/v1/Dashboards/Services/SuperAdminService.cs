using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Dashboards.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Dtos;
using SchoolManagement.Modules.v1.Schools.Models.Enums;

namespace SchoolManagement.Modules.v1.Dashboards.Services
{
    public class SuperAdminService
    {
        private readonly ApplicationDbContext _context;

        public SuperAdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<SuperAdminDashboardDto> GetSuperAdminDashboardAsync(CancellationToken cancellationToken = default)
        {
            var schoolsQuery = _context.Schools.AsNoTracking().Where(x => !x.IsDeleted);

            var totalSchools = await schoolsQuery.CountAsync(cancellationToken);
            var pendingVerificationSchools = await schoolsQuery.CountAsync(x => x.Status == SchoolStatus.PendingVerification, cancellationToken);
            var activeSchools = await schoolsQuery.CountAsync(x => x.Status == SchoolStatus.Active, cancellationToken);
            var rejectedSchools = await schoolsQuery.CountAsync(x => x.Status == SchoolStatus.Rejected, cancellationToken);
            var suspendedSchools = await schoolsQuery.CountAsync(x => x.Status == SchoolStatus.Suspended, cancellationToken);

            var totalSchoolAdmins = await _context.SchoolAdmins.AsNoTracking()
                                                                .CountAsync(x => x.IsActive, cancellationToken);

            var pendingSchoolAdminRequests = await _context.SchoolAdminRequests.AsNoTracking()
                                                                                .CountAsync(x => x.Status == ReviewStatus.Pending, cancellationToken);

            var pendingSchoolCodeChangeRequests = await _context.SchoolCodeChangeRequests.AsNoTracking()
                                                                                         .CountAsync(x => x.Status == ReviewStatus.Pending, cancellationToken);

            var pendingAuditLogAccessRequests = await _context.AuditLogAccessRequests.AsNoTracking()
                                                                                     .CountAsync(x => x.Status == Modules.v1.AuditLogs.Models.Enums.AuditLogAccessRequestStatus.Pending, cancellationToken);

            var recentSchoolRegistrations = await _context.Schools.AsNoTracking()
                                                                    .Where(x => !x.IsDeleted).OrderByDescending(x => x.CreatedAt).Take(10)
                                                                    .Select(x => new SuperAdminRecentSchoolDto
                                                                    {
                                                                        SchoolId = x.Id,
                                                                        SchoolPublicId = x.PublicId,
                                                                        SchoolName = x.Name,
                                                                        Email = x.Email,
                                                                        PhoneNumber = x.PhoneNumber,
                                                                        CityName = x.City != null ? x.City.Name : null,
                                                                        LogoFileId = x.LogoFileId,
                                                                        IsSchoolEmailVerified = x.EmailConfirmed,
                                                                        IsAdminEmailVerified = x.SchoolAdmins
                                                                            .Where(sa => sa.IsActive)
                                                                            .Select(sa => sa.ApplicationUser != null && sa.ApplicationUser.EmailConfirmed)
                                                                            .FirstOrDefault(),
                                                                        CreatedAt = x.CreatedAt,
                                                                        AdminName = x.SchoolAdmins
                                                                            .Where(sa => sa.IsActive)
                                                                            .Select(sa => sa.ApplicationUser != null ? sa.ApplicationUser.FullName : string.Empty)
                                                                            .FirstOrDefault() ?? string.Empty,
                                                                        AdminPhoneNumber = x.SchoolAdmins
                                                                            .Where(sa => sa.IsActive)
                                                                            .Select(sa => sa.ApplicationUser != null ? sa.ApplicationUser.PhoneNumber : string.Empty)
                                                                            .FirstOrDefault() ?? string.Empty,
                                                                        AdminEmail = x.SchoolAdmins
                                                                            .Where(sa => sa.IsActive)
                                                                            .Select(sa => sa.ApplicationUser != null ? sa.ApplicationUser.Email : string.Empty)
                                                                            .FirstOrDefault() ?? string.Empty
                                                                    })
                                                                    .ToListAsync(cancellationToken);

            var pendingSchools = await _context.Schools.AsNoTracking()
                                                        .Where(x => !x.IsDeleted && x.Status == SchoolStatus.PendingVerification)
                                                        .OrderByDescending(x => x.CreatedAt)
                                                        .Take(10)
                                                        .Select(x => new SuperAdminPendingSchoolDto
                                                        {
                                                            SchoolId = x.Id,
                                                            SchoolPublicId = x.PublicId,
                                                            SchoolName = x.Name,
                                                            CityName = x.City != null ? x.City.Name : null,
                                                            Email = x.Email,
                                                            AdminName = x.SchoolAdmins
                                                                .Where(sa => sa.IsActive)
                                                                .Select(sa => sa.ApplicationUser != null ? sa.ApplicationUser.FullName : string.Empty)
                                                                .FirstOrDefault() ?? string.Empty,
                                                            AdminEmail = x.SchoolAdmins
                                                                .Where(sa => sa.IsActive)
                                                                .Select(sa => sa.ApplicationUser != null ? sa.ApplicationUser.Email : string.Empty)
                                                                .FirstOrDefault() ?? string.Empty,
                                                            IsSchoolEmailVerified = x.EmailConfirmed,
                                                            IsAdminEmailVerified = x.SchoolAdmins
                                                                .Where(sa => sa.IsActive)
                                                                .Select(sa => sa.ApplicationUser != null && sa.ApplicationUser.EmailConfirmed)
                                                                .FirstOrDefault(),
                                                            CreatedAt = x.CreatedAt
                                                        })
                                                        .ToListAsync(cancellationToken);

            var recentSchoolAdminRequests = await _context.SchoolAdminRequests.AsNoTracking()
                                                                                .OrderByDescending(x => x.CreatedAt)
                                                                                .Take(10)
                                                                                .Select(x => new SuperAdminSchoolAdminRequestDto
                                                                                {
                                                                                    RequestId = x.Id,
                                                                                    SchoolId = x.SchoolId,
                                                                                    SchoolName = x.School != null ? x.School.Name : string.Empty,
                                                                                    RequestedByUserId = x.RequestedByUserId,
                                                                                    RequestedByName = x.RequestedByUser != null ? x.RequestedByUser.FullName : string.Empty,
                                                                                    ProposedAdminName = x.ProposedFullName,
                                                                                    ProposedAdminPhoneNumber = x.ProposedPhoneNumber,
                                                                                    ProposedAdminEmail = x.ProposedEmail ?? string.Empty,
                                                                                    CreatedAt = x.CreatedAt
                                                                                })
                                                                                .ToListAsync(cancellationToken);

            var recentAuditLogRequests = await _context.AuditLogAccessRequests.AsNoTracking()
                                                                                .OrderByDescending(x => x.CreatedAt)
                                                                                .Take(10)
                                                                                .Select(x => new SuperAdminAuditLogRequestDto
                                                                                {
                                                                                    RequestId = x.Id,
                                                                                    SchoolId = x.SchoolId,
                                                                                    SchoolName = x.School != null ? x.School.Name : string.Empty,
                                                                                    RequestedByUserId = x.RequestedByUserId,
                                                                                    RequestedByName = x.RequestedByUser != null ? x.RequestedByUser.FullName : string.Empty,
                                                                                    RequestedForRole = x.RequestedForRoleName,
                                                                                    FromDate = x.FromDate,
                                                                                    ToDate = x.ToDate,
                                                                                    CreatedAt = x.CreatedAt
                                                                                })
                                                                                .ToListAsync(cancellationToken);

            return new SuperAdminDashboardDto
            {
                TotalSchools = totalSchools,
                PendingVerificationSchools = pendingVerificationSchools,
                ActiveSchools = activeSchools,
                RejectedSchools = rejectedSchools,
                SuspendedSchools = suspendedSchools,
                TotalSchoolAdmins = totalSchoolAdmins,
                PendingSchoolAdminRequests = pendingSchoolAdminRequests,
                PendingSchoolCodeChangeRequests = pendingSchoolCodeChangeRequests,
                PendingAuditLogAccessRequests = pendingAuditLogAccessRequests,
                RecentSchoolRegistrations = recentSchoolRegistrations,
                PendingSchools = pendingSchools,
                RecentSchoolAdminRequests = recentSchoolAdminRequests,
                RecentAuditLogRequests = recentAuditLogRequests
            };
        }



        //===============================================================================================================================================================   
        public async Task<SuperAdminDashboardDto> ApproveSchoolAsync(string? superAdminId, ApproveSchoolRequestDto request,CancellationToken cancellationToken = default)
        {           
            if(superAdminId == null) { throw new UnauthorizedAccessException("Super Admin Id is null"); }
            var school = await _context.Schools.FirstOrDefaultAsync(x => x.Id == request.SchoolId, cancellationToken);  
            if (school == null) { throw new NotFoundException("Schol Not Found"); }

            var schoolAdmin = await _context.SchoolAdmins.FirstOrDefaultAsync(x => x.SchoolId == request.SchoolId && x.IsActive, cancellationToken);    
            if(schoolAdmin == null) { throw new NotFoundException("School Admin Not Found, School Registration is not done Completel"); }

            var schoolAdminUser = await _context.Users.FirstOrDefaultAsync(x => x.Id == schoolAdmin.ApplicationUserId, cancellationToken);  
            if(schoolAdminUser == null) { throw new NotFoundException("This school registers halfly"); }

            
            school.Status = SchoolStatus.Active;
            school.ReviewRemarks = request.Remarks;
            school.VerifiedByUserId = superAdminId;
            school.VerifiedAt= DateAndTime.NP;
            

            schoolAdmin.ApprovedByUserId = superAdminId;
            schoolAdmin.ApprovedAt = DateAndTime.NP;
            schoolAdmin.IsActive = true;

            _context.Schools.Update(school);
            _context.SchoolAdmins.Update(schoolAdmin);
            await _context.SaveChangesAsync(cancellationToken); 
            return await GetSuperAdminDashboardAsync(cancellationToken);
        }


        //===============================================================================================================================================================

        public async Task<SuperAdminDashboardDto> RejectSchoolAsync(string? superAdminId, RejectSchoolRequestDto request, CancellationToken cancellationToken = default)
        {
            if (superAdminId == null) { throw new UnauthorizedAccessException("Super Admin Id is null"); }

            var school = await _context.Schools.FirstOrDefaultAsync(x => x.Id == request.SchoooId, cancellationToken);
            if (school == null) { throw new NotFoundException("Schol Not Found"); }

            var schoolAdmin = await _context.SchoolAdmins.FirstOrDefaultAsync(x => x.SchoolId == request.SchoooId && x.IsActive, cancellationToken);
            

            school.Status= SchoolStatus.Rejected;
            school.ReviewRemarks = request.Reason;

            if (schoolAdmin!=null) 
            { 
                schoolAdmin.IsActive = false;               
                _context.SchoolAdmins.Update(schoolAdmin);
            }

            await _context.SaveChangesAsync(cancellationToken);
            return await GetSuperAdminDashboardAsync(cancellationToken);
        }

        //===============================================================================================================================================================

        public async Task<SuperAdminDashboardDto> SuspendSchoolAsync(string? superAdminId, SuspendSchoolRequestDto request, CancellationToken cancellationToken = default)
        {
            if (superAdminId == null) { throw new UnauthorizedAccessException("Super Admin Id is null"); }
            var school = await _context.Schools.FirstOrDefaultAsync(x => x.Id == request.SchoolId, cancellationToken);

            if (school == null) { throw new NotFoundException("Schol Not Found"); }
            var schoolAdmin = await _context.SchoolAdmins.FirstOrDefaultAsync(x => x.SchoolId == request.SchoolId && x.IsActive, cancellationToken);

            school.Status = SchoolStatus.Suspended;
            school.ReviewRemarks = request.Reason;

            if (schoolAdmin != null)
            {
                schoolAdmin.IsActive = false;
                _context.SchoolAdmins.Update(schoolAdmin);
            }
            await _context.SaveChangesAsync(cancellationToken);
            return await GetSuperAdminDashboardAsync(cancellationToken);
        }

        //===============================================================================================================================================================

       



















        }
}