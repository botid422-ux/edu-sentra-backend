using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Teachers.Models.Dtos;

namespace SchoolManagement.Modules.v1.Teachers.Services
{
    public class TeacherRoleService
    {
        private const string TeacherRole = "teacher";
        private const string HeadTeacherRole = "headteacher";
        private const string LibrarianRole = "librarian";

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TeacherRoleService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<TeacherRoleUpdateDto> GetTeacherRolesAsync(string applicationUserId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == applicationUserId && !x.IsDeleted, cancellationToken);
            if (user == null) throw new NotFoundException("User not found.");

            var roles = await _userManager.GetRolesAsync(user);
            return new TeacherRoleUpdateDto
            {
                ApplicationUserId = applicationUserId,
                IsHeadTeacher = roles.Contains(HeadTeacherRole),
                IsLibrarian = roles.Contains(LibrarianRole)
            };
        }

        public async Task<TeacherRoleUpdateDto> UpdateTeacherRolesAsync(string schoolId, TeacherRoleUpdateDto request, string updatedByUserId, CancellationToken cancellationToken = default)
        {
            var teacherExists = await _context.Teachers.AsNoTracking()
                .AnyAsync(x => x.SchoolId == schoolId && x.ApplicationUserId == request.ApplicationUserId && x.IsActive && !x.IsDeleted, cancellationToken);
            if (!teacherExists) throw new NotFoundException("Teacher not found in this school.");

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == request.ApplicationUserId && !x.IsDeleted, cancellationToken);
            if (user == null) throw new NotFoundException("User not found.");

            if (!await _userManager.IsInRoleAsync(user, TeacherRole))
            {
                await _userManager.AddToRoleAsync(user, TeacherRole);
            }

            await SetRoleAsync(user, HeadTeacherRole, request.IsHeadTeacher);
            await SetRoleAsync(user, LibrarianRole, request.IsLibrarian);

            user.UpdatedAt = DateAndTime.NP;
            await _userManager.UpdateAsync(user);

            return await GetTeacherRolesAsync(request.ApplicationUserId, cancellationToken);
        }

        private async Task SetRoleAsync(ApplicationUser user, string roleName, bool shouldHaveRole)
        {
            var hasRole = await _userManager.IsInRoleAsync(user, roleName);

            if (shouldHaveRole && !hasRole)
            {
                await _userManager.AddToRoleAsync(user, roleName);
            }
            else if (!shouldHaveRole && hasRole)
            {
                await _userManager.RemoveFromRoleAsync(user, roleName);
            }
        }
    }
}
