using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SchoolManagement.Infrastructure.Services.Jwt;

namespace SchoolManagement.Common.Auth;

public class SchoolAccessFilter : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
            return;

        var user = context.HttpContext.User;

        if (user.IsInRole(RoleNames.SuperAdmin))
            return;

        var schoolIdClaim = user.FindFirst(JwtTokenService.ClaimSchoolId)?.Value;
        if (string.IsNullOrWhiteSpace(schoolIdClaim))
            return;

        var requestSchoolId = context.HttpContext.Request.Query["schoolId"].FirstOrDefault()
                          ?? context.HttpContext.Request.RouteValues["schoolId"]?.ToString();

        if (string.IsNullOrWhiteSpace(requestSchoolId) &&
            (HttpMethods.IsPost(context.HttpContext.Request.Method) ||
             HttpMethods.IsPut(context.HttpContext.Request.Method)))
        {
            requestSchoolId = await TryExtractSchoolIdFromBodyAsync(context.HttpContext.Request);
        }

        if (string.IsNullOrWhiteSpace(requestSchoolId))
            return;

        if (!string.Equals(requestSchoolId, schoolIdClaim, StringComparison.OrdinalIgnoreCase))
        {
            context.Result = new ObjectResult(new
            {
                Success = false,
                Message = "You do not have access to this school's data.",
                StatusCode = 403
            })
            {
                StatusCode = 403
            };
        }
    }

    private static async Task<string?> TryExtractSchoolIdFromBodyAsync(HttpRequest request)
    {
        if (!request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true)
            return null;

        request.EnableBuffering();
        string body;
        using (var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true))
        {
            body = await reader.ReadToEndAsync();
        }
        request.Body.Position = 0;

        if (string.IsNullOrWhiteSpace(body))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("schoolId", out var prop) && prop.ValueKind == JsonValueKind.String)
                return prop.GetString();
        }
        catch
        {
        }

        return null;
    }
}
