using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using SchoolManagement.Common.Auth;
using SchoolManagement.Common.Middleware;
using SchoolManagement.Common.Responses;
using SchoolManagement.Infrastructure.Persistence;
using SchoolManagement.Infrastructure.Persistence.Seeders;
using SchoolManagement.Infrastructure.Services.Email;
using SchoolManagement.Infrastructure.Services.FileStorage;
using SchoolManagement.Infrastructure.Services.Jwt;
using SchoolManagement.Modules.v1.Academic.Services;
using SchoolManagement.Modules.v1.AuditLogs.Services;
using SchoolManagement.Modules.v1.Dashboards.Services;
using SchoolManagement.Modules.v1.Files.Services;
using SchoolManagement.Modules.v1.Identity.Models.Entities;
using SchoolManagement.Modules.v1.Identity.Services;
using SchoolManagement.Modules.v1.ReferenceData.Services;
using SchoolManagement.Modules.v1.Schools.Services;
using SchoolManagement.Modules.v1.Students.Services;
using SchoolManagement.Modules.v1.Teachers.Services;
using SchoolManagement.Modules.v1.Timetable.Services;
using SchoolManagement.Swagger;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;



Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithEnvironmentName()
    .WriteTo.File(
        new RenderedCompactJsonFormatter(),
        "Logs/log-.json",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,                 // keep 30 days of logs
        fileSizeLimitBytes: 5_000_000              // optional: max 5 MB per file
    )
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

//Add Database Connnection
//=======================================================================//
builder.Services.AddDataProtection();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//=======================================================================//

//Adding Services for Dependency Injection
//=======================================================================//
builder.Services.Configure<List<SmtpSettings>>(builder.Configuration.GetSection("SmtpSettings"));
builder.Services.AddScoped<IEmailService, RoundRobinEmailService>();
builder.Services.AddScoped<FileStorageService>();
builder.Services.AddScoped<FileService>();
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<OtpService>();
builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<SchoolService>();

builder.Services.AddScoped<SchoolRegistrationService>();
builder.Services.AddScoped<SuperAdminService>();
builder.Services.AddScoped<SchoolAdminService>();
builder.Services.AddScoped<AuditLogService>();
builder.Services.AddScoped<AuditLogRequestService>();
builder.Services.AddScoped<AcademicYearService>();
builder.Services.AddScoped<SectionService>();
builder.Services.AddScoped<TeacherService>();
builder.Services.AddScoped<EnrollmentService>();
builder.Services.AddScoped<ClassService>();
builder.Services.AddScoped<SubjectService>();
builder.Services.AddScoped<BellScheduleService>();
builder.Services.AddScoped<TimetableService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Academic.Services.HolidayService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Attendance.Services.AttendanceService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Attendance.Services.AttendanceReportService>();
builder.Services.AddHostedService<SchoolManagement.Modules.v1.Attendance.Services.AttendanceMaintenanceService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Assignments.Services.AssignmentService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Assignments.Services.AssignmentSubmissionService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Schools.Services.GuardianRelationshipTypeService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Guardians.Services.GuardianService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Guardians.Services.GuardianLinkService>();

// =========== Exams Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Exams.Services.ExamService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Exams.Services.ExamPaperService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Exams.Services.ExamSectionService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Exams.Services.MarkService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Exams.Services.ResultService>();

// =========== Fees Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Fees.Services.FeeHeadService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Fees.Services.ClassFeeStructureService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Fees.Services.StudentFeeService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Fees.Services.PaymentProofService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Fees.Services.ReceiptService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Fees.Services.CurrencyService>();

// =========== Library Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Library.Services.BookService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Library.Services.BookIssueService>();

// =========== Reports Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Reports.Services.ReportService>();

// =========== Identity Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Identity.Services.ProfileService>();

// =========== Students Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Students.Services.StudentApplicationService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Students.Services.PromotionService>();

// =========== Teachers Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Teachers.Services.TeacherApplicationService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Teachers.Services.TeacherRoleService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Teachers.Services.TeacherAssignmentService>();

// =========== Guardians Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Guardians.Services.GuardianApplicationService>();

// =========== Events Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Events.Services.EventService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Events.Services.EventMediaService>();

// =========== Notices Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Notices.Services.NoticeService>();

// =========== Study Materials Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.StudyMaterials.Services.StudyMaterialService>();

// =========== School Payment Methods Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Schools.Services.SchoolPaymentMethodService>();

// =========== Leave Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Leave.Services.LeaveRequestService>();

// =========== Notifications Module ===========
builder.Services.AddScoped<SchoolManagement.Modules.v1.Notifications.Services.NotificationService>();
builder.Services.AddScoped<SchoolManagement.Modules.v1.Notifications.Services.DeviceTokenService>();


//Add Identity and Authentication
//=======================================================================//
builder.Services.AddIdentityCore<ApplicationUser>(
    options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    options.ClaimsIdentity.UserIdClaimType = ClaimTypes.NameIdentifier;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddUserManager<UserManager<ApplicationUser>>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
}
  )
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var userId = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userName = context.Principal?.FindFirst(ClaimTypes.Name)?.Value;
                Log.Information($"✓ JWT token validated successfully for user: {userName} (ID: {userId})");
                Console.WriteLine($"✓ JWT Authentication successful: {userName}");
                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                Log.Error($"✗ JWT Authentication failed: {context.Exception?.Message}");
                Console.WriteLine($"✗ JWT Authentication failed: {context.Exception?.Message}");

                if (context.Exception is SecurityTokenExpiredException)
                {
                    Console.WriteLine("  → Token has expired");
                }
                else if (context.Exception is SecurityTokenInvalidSignatureException)
                {
                    Console.WriteLine("  → Token signature is invalid");
                }
                else if (context.Exception is SecurityTokenInvalidIssuerException)
                {
                    Console.WriteLine("  → Token issuer is invalid");
                }
                else if (context.Exception is SecurityTokenInvalidAudienceException)
                {
                    Console.WriteLine("  → Token audience is invalid");
                }

                return Task.CompletedTask;
            },
        };
    });

//=======================================================================//

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddControllers(options =>
    {
        options.Filters.Add<SchoolAccessFilter>();
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        //options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;    //It removes null values form json data
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(x => $"{e.Key}: {x.ErrorMessage}"))
                .ToList();

            var response = new ApiErrorResponse(
                400,
                "Validation failed. Please check the submitted data.",
                errors,
                context.HttpContext.TraceIdentifier);

            return new BadRequestObjectResult(response);
        };
    });

// Configure CORS to allow requests from React development servers and production domains
// Configure CORS to allow requests from React development servers and production domains
//=======================================================================//
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost",
                             "https://localhost",
                             "http://127.0.0.1:5500",
                             "http://192.168.1.95",
                             "https://192.168.1.95",
                             "http://schoolapi.shamir.com.np",
                             "https://schoolapi.shamir.com.np",
                             "https://test.shamir.com.np",                           
                             "https://www.schoolapi.shamir.com.np",
                             "http://127.0.0.1:5501",
                             "null"
                             )
       .AllowAnyHeader()
       .AllowAnyMethod()
       .AllowCredentials()
       .SetIsOriginAllowed(origin =>
       {
           if (string.IsNullOrEmpty(origin) || origin == "null") return true;

           return origin.StartsWith("http://localhost:") ||
                  origin.StartsWith("https://localhost:") ||
                  origin.StartsWith("http://192.168.1.95") ||
                  origin.StartsWith("https://192.168.1.95") ||
                  origin.StartsWith("http://127.0.0.1:") ||
                  origin.StartsWith("https://127.0.0.1:") ||
                  origin.StartsWith("http://test.shamir.com.np") ||
                  origin.StartsWith("https://test.shamir.com.np") ||
                  origin.StartsWith("http://schoolapi.shamir.com.np") ||
                  origin.StartsWith("https://schoolapi.shamir.com.np");
       });
    });
});

//=======================================================================//

//FOR SWAGGER AND API VERSIONING
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});
builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                               ForwardedHeaders.XForwardedProto |
                               ForwardedHeaders.XForwardedHost;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});


builder.Services.AddSwaggerGen(options =>
{
    var provider = builder.Services.BuildServiceProvider()
        .GetRequiredService<IApiVersionDescriptionProvider>();

    foreach (var description in provider.ApiVersionDescriptions)
    {
        options.SwaggerDoc(description.GroupName, new OpenApiInfo
        {
            Title = $"School API {description.GroupName}",
            Version = description.ApiVersion.ToString()
        });
    }

    // Set the path to the XML documentation file
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    options.DocumentFilter<SwaggerTagOrderDocumentFilter>();
    options.OperationFilter<TestedEndpointDocumentationOperationFilter>();
    options.OrderActionsBy(api =>
        $"{api.GroupName}_{api.HttpMethod}_{api.RelativePath}");

options.TagActionsBy(api =>
{
    var controller = api.ActionDescriptor.RouteValues["controller"] ?? string.Empty;
    var relativePath = api.RelativePath?.ToLowerInvariant() ?? string.Empty;

    var tag = controller switch
    {
        "Auth" or "Profile" => "Auth",
        "Files" or "Location" => "Foundation",

        "PublicSchool" or "School" or "SuperAdmin" or "SchoolAdmin" or "SchoolAdminRequests" or "SchoolCodeRequests" or "SchoolPaymentMethods" or "GuardianRelationshipTypes" or "Registration" when relativePath.Contains("school")
            => "School Registration",

        "AcademicYears" or "Classes" or "Sections" or "Subjects" or "Holidays" or "GradeScales"
            => "Academic Setup",

        "TeacherApplications" or "Teachers" or "TeacherRoles" or "TeacherAssignments"
            => "Teacher",

        "Student" or "Students" or "StudentApplications" or "Guardians" or "GuardianApplications" or "GuardianLinks" or "Registration" when relativePath.Contains("student")
            => "Student",

        "Enrollments" or "Promotions" => "Enrollment",

        "BellSchedules" or "Timetables" => "Timetable",

        "Attendance" or "AttendanceReports" or "LeaveRequests" => "Attendance",

        "Exams" or "ExamSections" or "ExamPapers" or "Marks" or "Results"
            => "Exams & Results",

        "FeeHeads" or "ClassFeeStructures" or "StudentFees" or "PaymentProofs" or "Receipts"
            => "Fees & Payments",

        "Notices" or "StudyMaterials" or "Assignments" or "AssignmentSubmissions" or "Events" or "EventMedia"
            => "Content & Events",

        "Books" or "BookIssues" => "Library",

        "Notifications" or "DeviceTokens" or "AuditLogs" or "AuditLogRequests" or "Reports"
            => "System",

        _ => controller
    };

    return new[] { tag };
});


    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token below"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Document filter to reorder tags according to a desired controller sequence.
// (TagOrderDocumentFilter moved above to avoid top-level declaration after statements)

// ______________________________________________________________\\
//                   |      School Management    |
//                   |---------------------------|
//                   |       _           _       |
//                   |          -____-           |
//                   |___________________________|
// ---------------------------------------------------------------\\

var app = builder.Build();

// Global exception handling middleware — eliminates try/catch blocks in all controllers
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors("AllowReact");

app.UseStaticFiles();

app.UseSwagger(options =>
{
    options.PreSerializeFilters.Add((swagger, httpReq) =>
    {
        var scheme = httpReq.Headers["X-Forwarded-Proto"].FirstOrDefault() ?? httpReq.Scheme;
        var host = httpReq.Headers["X-Forwarded-Host"].FirstOrDefault() ?? httpReq.Host.Value;
        var pathBase = httpReq.Headers["X-Forwarded-Prefix"].FirstOrDefault() ?? httpReq.PathBase.Value;

        swagger.Servers = new List<OpenApiServer>
        {
            new() { Url = $"{scheme}://{host}{pathBase}" }
        };
    });
});

app.UseSwaggerUI(options =>
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

    foreach (var description in provider.ApiVersionDescriptions)
    {
        options.SwaggerEndpoint(
            $"./{description.GroupName}/swagger.json",
            description.GroupName.ToUpperInvariant());
    }
    options.DocumentTitle = "School Management API Docs";
    options.InjectJavascript("/swagger-ui/swagger-auth.js");
});

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
    await RoleSeeder.SeedRolesAsync(scope.ServiceProvider);
    await LocationSeeder.SeedLocationsAsync(scope.ServiceProvider);
    await UserSeeder.SeedSuperAdminAsync(scope.ServiceProvider);
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapControllers();
Console.WriteLine("✓ API started successfully");
Log.Information("✓ API started successfully");

app.Run();

