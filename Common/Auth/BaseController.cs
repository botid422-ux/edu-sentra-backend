using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Common.Responses;
using SchoolManagement.Modules.v1.Identity.Models.Entities;

namespace SchoolManagement.Common.Auth
{
    /// <summary>
    /// Base controller for all API controllers in SchoolManagement.
    /// Provides:
    /// - Current user resolution (UserId, CurrentUser, CurrentUserRoles)
    /// - Standardized ApiResponse success helpers
    /// - Consistent pattern for all derived controllers
    /// 
    /// Derived controllers should NOT use try/catch blocks — let exceptions 
    /// propagate to the global ExceptionHandlingMiddleware.
    /// </summary>
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public abstract class BaseController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private ApplicationUser? _cachedUser;
        private IList<string>? _cachedRoles;

        protected BaseController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        /// <summary>
        /// Gets the current authenticated user's ID.
        /// Returns null if not authenticated.
        /// </summary>
        protected string? UserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>
        /// Gets the current authenticated user's email.
        /// </summary>
        protected string? UserEmail =>
            User.FindFirstValue(ClaimTypes.Email);

        /// <summary>
        /// Gets the current authenticated user's name.
        /// </summary>
        protected string? UserName =>
            User.FindFirstValue(ClaimTypes.Name);

        /// <summary>
        /// Retrieves the full ApplicationUser for the current request.
        /// Results are cached per request.
        /// </summary>
        protected async Task<ApplicationUser?> CurrentUserAsync()
        {
            if (_cachedUser != null)
                return _cachedUser;

            if (UserId == null)
                return null;

            _cachedUser = await _userManager.FindByIdAsync(UserId);
            return _cachedUser;
        }

        /// <summary>
        /// Gets the roles for the current user. Cached per request.
        /// </summary>
        protected async Task<IList<string>> CurrentUserRolesAsync()
        {
            if (_cachedRoles != null)
                return _cachedRoles;

            var user = await CurrentUserAsync();
            if (user == null)
            {
                _cachedRoles = new List<string>();
                return _cachedRoles;
            }

            _cachedRoles = await _userManager.GetRolesAsync(user);
            return _cachedRoles;
        }

        /// <summary>
        /// Returns a standardized 200 OK success response.
        /// </summary>
        protected IActionResult Ok<T>(T data, string message = "Request completed successfully.")
        {
            return base.Ok(ApiResponse<T>.SuccessResponse(data, message));
        }

        /// <summary>
        /// Returns a 200 OK with the created/updated object.
        /// </summary>
        protected IActionResult CreatedResponse<T>(T data, string message = "Resource created successfully.")
        {
            return base.Ok(ApiResponse<T>.SuccessResponse(data, message));
        }

        /// <summary>
        /// Returns a 200 OK with a boolean success result.
        /// </summary>
        protected IActionResult SuccessResponse(string message = "Operation completed successfully.")
        {
            return base.Ok(ApiResponse<object>.SuccessResponse(true, message));
        }

        /// <summary>
        /// Requires that the current user exists and is authenticated. 
        /// Throws ForbiddenException if not.
        /// </summary>
        protected async Task<ApplicationUser> RequireCurrentUserAsync()
        {
            var user = await CurrentUserAsync();
            if (user == null)
                throw new Exceptions.ForbiddenException("Please login and try again.");
            return user;
        }
    }
}
