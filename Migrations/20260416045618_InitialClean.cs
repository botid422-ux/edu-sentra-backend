using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialClean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsoCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "States",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CountryId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_States", x => x.Id);
                    table.ForeignKey(
                        name: "FK_States_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StateId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AcademicClasses",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    TotalPeriodsPerWeek = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicClasses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AcademicYears",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PublishedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicYears", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfilePhotoFileId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsSuperAdmin = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmailOtps",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Purpose = table.Column<int>(type: "int", nullable: false),
                    CodeHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailOtps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailOtps_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PasswordResetHistories",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ResetAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasswordResetHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PasswordResetHistories_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedByTokenId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RevokedByIpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleType = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserDeviceTokens",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DevicePlatform = table.Column<int>(type: "int", nullable: false),
                    DeviceToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastSeenAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDeviceTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDeviceTokens_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PreferredDateFormat = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPreferences_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Assignments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DueAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assignments_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AssignmentSubmissionAttachments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AssignmentSubmissionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FileId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignmentSubmissionAttachments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssignmentSubmissions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AssignmentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EnrollmentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SubmissionType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TeacherRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignmentSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssignmentSubmissions_AspNetUsers_CheckedByUserId",
                        column: x => x.CheckedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignmentSubmissions_Assignments_AssignmentId",
                        column: x => x.AssignmentId,
                        principalTable: "Assignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceSessions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AttendanceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WeeklyTimetableEntryId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BellScheduleSlotId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeachingPeriodNumber = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SubmittedByTeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LockedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BellScheduleSlotId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SubmittedByTeacherId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceSessions_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttendanceSessions_AspNetUsers_SubmittedByTeacherId",
                        column: x => x.SubmittedByTeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AttendanceSessions_AspNetUsers_SubmittedByTeacherId1",
                        column: x => x.SubmittedByTeacherId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AuditLogAccessRequests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestedForRoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ToDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AvailableFromUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FulfilledByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FulfilledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FulfilledByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogAccessRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogAccessRequests_AspNetUsers_FulfilledByUserId",
                        column: x => x.FulfilledByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditLogAccessRequests_AspNetUsers_FulfilledByUserId1",
                        column: x => x.FulfilledByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AuditLogAccessRequests_AspNetUsers_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditLogAccessRequests_AspNetUsers_RequestedByUserId1",
                        column: x => x.RequestedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ActorUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ActorRoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntityName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    OldValuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValuesJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActorUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_AspNetUsers_ActorUserId",
                        column: x => x.ActorUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditLogs_AspNetUsers_ActorUserId1",
                        column: x => x.ActorUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BellScheduleDays",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Weekday = table.Column<int>(type: "int", nullable: false),
                    IsWorkingDay = table.Column<bool>(type: "bit", nullable: false),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcademicYearId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BellScheduleDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BellScheduleDays_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BellScheduleDays_AcademicYears_AcademicYearId1",
                        column: x => x.AcademicYearId1,
                        principalTable: "AcademicYears",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BellScheduleSlots",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BellScheduleDayId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SlotOrder = table.Column<int>(type: "int", nullable: false),
                    SlotType = table.Column<int>(type: "int", nullable: false),
                    TeachingPeriodNumber = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BellScheduleSlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BellScheduleSlots_BellScheduleDays_BellScheduleDayId",
                        column: x => x.BellScheduleDayId,
                        principalTable: "BellScheduleDays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookIssues",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BookId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BorrowerUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BorrowerRoleType = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IssuedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReturnedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReturnedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookIssues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookIssues_AspNetUsers_BorrowerUserId",
                        column: x => x.BorrowerUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BookIssues_AspNetUsers_IssuedByUserId",
                        column: x => x.IssuedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BookIssues_AspNetUsers_ReturnedByUserId",
                        column: x => x.ReturnedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookRenewals",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BookIssueId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RenewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RenewedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PreviousDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NewDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookRenewals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookRenewals_AspNetUsers_RenewedByUserId",
                        column: x => x.RenewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BookRenewals_BookIssues_BookIssueId",
                        column: x => x.BookIssueId,
                        principalTable: "BookIssues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LibraryReminders",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BookIssueId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SentToUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ChannelType = table.Column<int>(type: "int", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibraryReminders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LibraryReminders_AspNetUsers_SentToUserId",
                        column: x => x.SentToUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LibraryReminders_BookIssues_BookIssueId",
                        column: x => x.BookIssueId,
                        principalTable: "BookIssues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Publisher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Isbn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ShelfCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassFeeStructureItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassFeeStructureId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeeHeadId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GraceDays = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FeeHeadId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassFeeStructureItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassFeeStructures",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicClassId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassFeeStructures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassFeeStructures_AcademicClasses_AcademicClassId",
                        column: x => x.AcademicClassId,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClassFeeStructures_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClassTeacherAssignments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AssignedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassTeacherAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassTeacherAssignments_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClassTeacherAssignments_AspNetUsers_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicClassId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SectionId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RollNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enrollment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollment_AcademicClasses_AcademicClassId",
                        column: x => x.AcademicClassId,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Enrollment_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentAttendanceRecords",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AttendanceSessionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EnrollmentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    MarkedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    MarkedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAttendanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentAttendanceRecords_AspNetUsers_MarkedByUserId",
                        column: x => x.MarkedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAttendanceRecords_AttendanceSessions_AttendanceSessionId",
                        column: x => x.AttendanceSessionId,
                        principalTable: "AttendanceSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAttendanceRecords_Enrollment_EnrollmentId",
                        column: x => x.EnrollmentId,
                        principalTable: "Enrollment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventAudiences",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EventId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TargetType = table.Column<int>(type: "int", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventAudiences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventMediaAudiences",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EventMediaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TargetType = table.Column<int>(type: "int", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventMediaAudiences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventDate = table.Column<DateOnly>(type: "date", nullable: false),
                    VisibilityType = table.Column<int>(type: "int", nullable: false),
                    AllowStudentUploads = table.Column<bool>(type: "bit", nullable: false),
                    StudentUploadsCloseAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PublicationStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PublishedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Events_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Events_AspNetUsers_CreatedByUserId1",
                        column: x => x.CreatedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Events_AspNetUsers_PublishedByUserId",
                        column: x => x.PublishedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Events_AspNetUsers_PublishedByUserId1",
                        column: x => x.PublishedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EventsMedias",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EventId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FileId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MediaType = table.Column<int>(type: "int", nullable: false),
                    UploadedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    VisibilityType = table.Column<int>(type: "int", nullable: false),
                    PublicationStatus = table.Column<int>(type: "int", nullable: false),
                    PublishedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventsMedias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventsMedias_AspNetUsers_PublishedByUserId",
                        column: x => x.PublishedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventsMedias_AspNetUsers_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventsMedias_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Exams",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exams_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Exams_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Exams_AspNetUsers_CreatedByUserId1",
                        column: x => x.CreatedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExamSections",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExamId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GradeScaleVersionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ResultStatus = table.Column<int>(type: "int", nullable: false),
                    IsFinalized = table.Column<bool>(type: "bit", nullable: false),
                    FinalizedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FinalizedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PublishedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StudentDownloadOpen = table.Column<bool>(type: "bit", nullable: false),
                    GuardianDownloadOpen = table.Column<bool>(type: "bit", nullable: false),
                    FinalizedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExamSections_AspNetUsers_FinalizedByUserId",
                        column: x => x.FinalizedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExamSections_AspNetUsers_FinalizedByUserId1",
                        column: x => x.FinalizedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExamSections_AspNetUsers_PublishedByUserId",
                        column: x => x.PublishedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExamSections_AspNetUsers_PublishedByUserId1",
                        column: x => x.PublishedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExamSections_Exams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExamsPapers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExamSectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MaxMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PassMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HasPractical = table.Column<bool>(type: "bit", nullable: false),
                    PracticalMaxMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AssignmentContributionPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WorkflowStatus = table.Column<int>(type: "int", nullable: false),
                    ReVerifiedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReVerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinalizedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FinalizedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReVerifiedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FinalizedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamsPapers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExamsPapers_AspNetUsers_FinalizedByUserId",
                        column: x => x.FinalizedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExamsPapers_AspNetUsers_FinalizedByUserId1",
                        column: x => x.FinalizedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExamsPapers_AspNetUsers_ReVerifiedByUserId",
                        column: x => x.ReVerifiedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExamsPapers_AspNetUsers_ReVerifiedByUserId1",
                        column: x => x.ReVerifiedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExamsPapers_ExamSections_ExamSectionId",
                        column: x => x.ExamSectionId,
                        principalTable: "ExamSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentExamMarks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ExamPaperId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EnrollmentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MarkEntryStatus = table.Column<int>(type: "int", nullable: false),
                    TheoryMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ManualPracticalMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AssignmentPracticalMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalObtainedMarks = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentExamMarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentExamMarks_Enrollment_EnrollmentId",
                        column: x => x.EnrollmentId,
                        principalTable: "Enrollment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentExamMarks_ExamsPapers_ExamPaperId",
                        column: x => x.ExamPaperId,
                        principalTable: "ExamsPapers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeeHeads",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FrequencyType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeHeads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeePaymentAllocations",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeePaymentProofId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentFeeDueId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AmountAllocated = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FeePaymentProofId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudentFeeDueId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeePaymentAllocations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeePaymentProofs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PayerUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolPaymentMethodId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ScreenshotFileId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VerifiedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PayerUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SchoolPaymentMethodId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ScreenshotFileId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeePaymentProofs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeePaymentProofs_AspNetUsers_PayerUserId",
                        column: x => x.PayerUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeePaymentProofs_AspNetUsers_PayerUserId1",
                        column: x => x.PayerUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeePaymentProofs_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeePaymentProofs_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeeReceiptReversals",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeeReceiptId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ReversedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ReversedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReversedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FeeReceiptId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeReceiptReversals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeReceiptReversals_AspNetUsers_ReversedByUserId",
                        column: x => x.ReversedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeeReceiptReversals_AspNetUsers_ReversedByUserId1",
                        column: x => x.ReversedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeeReceipts",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeePaymentProofId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    GeneratedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GeneratedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StudentDownloadOpen = table.Column<bool>(type: "bit", nullable: false),
                    GuardianDownloadOpen = table.Column<bool>(type: "bit", nullable: false),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    GeneratedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FeePaymentProofId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeReceipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeReceipts_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeReceipts_AspNetUsers_GeneratedByUserId",
                        column: x => x.GeneratedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeeReceipts_AspNetUsers_GeneratedByUserId1",
                        column: x => x.GeneratedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeReceipts_FeePaymentProofs_FeePaymentProofId",
                        column: x => x.FeePaymentProofId,
                        principalTable: "FeePaymentProofs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeeReceipts_FeePaymentProofs_FeePaymentProofId1",
                        column: x => x.FeePaymentProofId1,
                        principalTable: "FeePaymentProofs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeeReminderLogs",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentFeeDueId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SentToUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ChannelType = table.Column<int>(type: "int", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SentToUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudentFeeDueId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeReminderLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeReminderLogs_AspNetUsers_SentToUserId",
                        column: x => x.SentToUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeeReminderLogs_AspNetUsers_SentToUserId1",
                        column: x => x.SentToUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FinalGpaGradeScaleItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GradeScaleVersionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MinGpa = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxGpa = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LetterGrade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinalGpaGradeScaleItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GradeScaleVersions",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    LockedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    LockedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeScaleVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeScaleVersions_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeScaleVersions_AspNetUsers_LockedByUserId",
                        column: x => x.LockedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubjectGradeScaleItems",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GradeScaleVersionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MinPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LetterGrade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GradePoint = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectGradeScaleItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubjectGradeScaleItems_GradeScaleVersions_GradeScaleVersionId",
                        column: x => x.GradeScaleVersionId,
                        principalTable: "GradeScaleVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GuardianApplications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GuardianRelationshipTypeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedGuardianId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuardianApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuardianApplications_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GuardianApplications_AspNetUsers_ApplicationUserId1",
                        column: x => x.ApplicationUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GuardianApplications_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GuardianApplications_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GuardianRelationshipTypes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuardianRelationshipTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Guardians",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApprovedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guardians", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Guardians_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Guardians_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GuardianStudentLinkRequests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GuardianId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GuardianRelationshipTypeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuardianStudentLinkRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinkRequests_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinkRequests_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinkRequests_GuardianRelationshipTypes_GuardianRelationshipTypeId",
                        column: x => x.GuardianRelationshipTypeId,
                        principalTable: "GuardianRelationshipTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinkRequests_Guardians_GuardianId",
                        column: x => x.GuardianId,
                        principalTable: "Guardians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GuardianStudentLinks",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GuardianId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GuardianRelationshipTypeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    ApprovedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuardianStudentLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinks_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinks_AspNetUsers_ApprovedByUserId1",
                        column: x => x.ApprovedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinks_GuardianRelationshipTypes_GuardianRelationshipTypeId",
                        column: x => x.GuardianRelationshipTypeId,
                        principalTable: "GuardianRelationshipTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GuardianStudentLinks_Guardians_GuardianId",
                        column: x => x.GuardianId,
                        principalTable: "Guardians",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Holidays",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Holidays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Holidays_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRequests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicantRoleType = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FromDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NumberOfDays = table.Column<int>(type: "int", nullable: false),
                    TeacherLeaveReasonType = table.Column<int>(type: "int", nullable: true),
                    ReasonText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttachmentFileId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TeacherId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AttachmentFileId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_AspNetUsers_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_AspNetUsers_RequestedByUserId1",
                        column: x => x.RequestedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_LeaveRequests_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Notices",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VisibilityType = table.Column<int>(type: "int", nullable: false),
                    PublishAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpireAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    PublishedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PublishedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notices_AspNetUsers_PublishedByUserId",
                        column: x => x.PublishedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Notices_AspNetUsers_PublishedByUserId1",
                        column: x => x.PublishedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "NoticesAttachment",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NoticeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FileId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FileId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    NoticeId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoticesAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NoticesAttachment_Notices_NoticeId",
                        column: x => x.NoticeId,
                        principalTable: "Notices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NoticesAttachment_Notices_NoticeId1",
                        column: x => x.NoticeId1,
                        principalTable: "Notices",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    ReferenceType = table.Column<int>(type: "int", nullable: false),
                    ReferenceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApplicationUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_ApplicationUserId1",
                        column: x => x.ApplicationUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PromotionRecords",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FromEnrollmentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ToAcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ToAcademicClassId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ToSectionId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    NewRollNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Outcome = table.Column<int>(type: "int", nullable: false),
                    PromotedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PromotedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FromEnrollmentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ToAcademicYearId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ToAcademicClassId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ToSectionId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PromotedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromotionRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PromotionRecords_AcademicClasses_ToAcademicClassId",
                        column: x => x.ToAcademicClassId,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionRecords_AcademicClasses_ToAcademicClassId1",
                        column: x => x.ToAcademicClassId1,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PromotionRecords_AcademicYears_ToAcademicYearId",
                        column: x => x.ToAcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionRecords_AcademicYears_ToAcademicYearId1",
                        column: x => x.ToAcademicYearId1,
                        principalTable: "AcademicYears",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PromotionRecords_AspNetUsers_PromotedByUserId",
                        column: x => x.PromotedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionRecords_AspNetUsers_PromotedByUserId1",
                        column: x => x.PromotedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PromotionRecords_Enrollment_FromEnrollmentId",
                        column: x => x.FromEnrollmentId,
                        principalTable: "Enrollment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromotionRecords_Enrollment_FromEnrollmentId1",
                        column: x => x.FromEnrollmentId1,
                        principalTable: "Enrollment",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SchoolAdminRequests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProposedFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProposedPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProposedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposedDateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    ProposedAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedSchoolAdminId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RequestedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolAdminRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolAdminRequests_AspNetUsers_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolAdminRequests_AspNetUsers_RequestedByUserId1",
                        column: x => x.RequestedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SchoolAdminRequests_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolAdminRequests_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SchoolAdmins",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApprovedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolAdmins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolAdmins_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolAdmins_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SchoolCodeChangeRequests",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestedCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RequestedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolCodeChangeRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolCodeChangeRequests_AspNetUsers_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolCodeChangeRequests_AspNetUsers_RequestedByUserId1",
                        column: x => x.RequestedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SchoolCodeChangeRequests_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SchoolCodeChangeRequests_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SchoolDocuments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FileId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SchoolPaymentMethods",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MethodType = table.Column<int>(type: "int", nullable: false),
                    AccountName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QrFileId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    QrFileId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolPaymentMethods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Schools",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PublicId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    EstablishedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CountryId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StateId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CityId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcademicDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GradeRangeFrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GradeRangeTo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoFileId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DocumentFileIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerifiedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StudentBorrowLimit = table.Column<int>(type: "int", nullable: false),
                    TeacherBorrowLimit = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schools", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Schools_AspNetUsers_VerifiedByUserId",
                        column: x => x.VerifiedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Schools_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Schools_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Schools_States_StateId",
                        column: x => x.StateId,
                        principalTable: "States",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sections",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicClassId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sections_AcademicClasses_AcademicClassId",
                        column: x => x.AcademicClassId,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sections_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sections_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StoredFiles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoredFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RelativePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    UploadedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IsPublic = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoredFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoredFiles_AspNetUsers_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StoredFiles_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentApplications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicClassId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    RejectionCount = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedStudentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApplicationUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcademicYearId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcademicClassId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentApplications_AcademicClasses_AcademicClassId",
                        column: x => x.AcademicClassId,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_AcademicClasses_AcademicClassId1",
                        column: x => x.AcademicClassId1,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentApplications_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_AcademicYears_AcademicYearId1",
                        column: x => x.AcademicYearId1,
                        principalTable: "AcademicYears",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentApplications_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_AspNetUsers_ApplicationUserId1",
                        column: x => x.ApplicationUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentApplications_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentApplications_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentApplications_Schools_SchoolId1",
                        column: x => x.SchoolId1,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudentMaterials",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    PublishedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PublishedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentMaterials_AspNetUsers_PublishedByUserId",
                        column: x => x.PublishedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentMaterials_AspNetUsers_PublishedByUserId1",
                        column: x => x.PublishedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentMaterials_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentMaterials_Schools_SchoolId1",
                        column: x => x.SchoolId1,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RollNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdmissionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Students_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Students_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicClassId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubjectType = table.Column<int>(type: "int", nullable: false),
                    CreditHours = table.Column<int>(type: "int", nullable: false),
                    HasPractical = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AcademicClassId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subjects_AcademicClasses_AcademicClassId",
                        column: x => x.AcademicClassId,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subjects_AcademicClasses_AcademicClassId1",
                        column: x => x.AcademicClassId1,
                        principalTable: "AcademicClasses",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Subjects_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subjects_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeacherApplications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AppliedSubjectText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AttemptCount = table.Column<int>(type: "int", nullable: false),
                    RejectionCount = table.Column<int>(type: "int", nullable: false),
                    RejectionReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedTeacherId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApplicationUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ReviewedByUserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherApplications_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherApplications_AspNetUsers_ApplicationUserId1",
                        column: x => x.ApplicationUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherApplications_AspNetUsers_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherApplications_AspNetUsers_ReviewedByUserId1",
                        column: x => x.ReviewedByUserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherApplications_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherApplications_Schools_SchoolId1",
                        column: x => x.SchoolId1,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    Qualification = table.Column<int>(type: "int", nullable: true),
                    ExpertiseSubject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeachingStartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ApprovedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teachers_AspNetUsers_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Teachers_AspNetUsers_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Teachers_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentMaterialAttachments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudyMaterialId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FileId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FileId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudyMaterialId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentMaterialAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentMaterialAttachments_StoredFiles_FileId",
                        column: x => x.FileId,
                        principalTable: "StoredFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentMaterialAttachments_StoredFiles_FileId1",
                        column: x => x.FileId1,
                        principalTable: "StoredFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentMaterialAttachments_StudentMaterials_StudyMaterialId",
                        column: x => x.StudyMaterialId,
                        principalTable: "StudentMaterials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentMaterialAttachments_StudentMaterials_StudyMaterialId1",
                        column: x => x.StudyMaterialId1,
                        principalTable: "StudentMaterials",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeDues",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EnrollmentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FeeHeadId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DueType = table.Column<int>(type: "int", nullable: false),
                    DueYear = table.Column<int>(type: "int", nullable: true),
                    DueMonth = table.Column<int>(type: "int", nullable: true),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsSystemGenerated = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    EnrollmentId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FeeHeadId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeDues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_Enrollment_EnrollmentId",
                        column: x => x.EnrollmentId,
                        principalTable: "Enrollment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_Enrollment_EnrollmentId1",
                        column: x => x.EnrollmentId1,
                        principalTable: "Enrollment",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_FeeHeads_FeeHeadId",
                        column: x => x.FeeHeadId,
                        principalTable: "FeeHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_FeeHeads_FeeHeadId1",
                        column: x => x.FeeHeadId1,
                        principalTable: "FeeHeads",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentFeeDues_Students_StudentId1",
                        column: x => x.StudentId1,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TeacherSubjectAssignments",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AssignedByUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherSubjectAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherSubjectAssignments_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherSubjectAssignments_AspNetUsers_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherSubjectAssignments_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherSubjectAssignments_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherSubjectAssignments_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherSubjectAssignments_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WeeklyTimetableEntries",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicYearId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SectionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Weekday = table.Column<int>(type: "int", nullable: false),
                    BellScheduleSlotId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AcademicYearId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SectionId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SubjectId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TeacherId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    BellScheduleSlotId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyTimetableEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_AcademicYears_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_AcademicYears_AcademicYearId1",
                        column: x => x.AcademicYearId1,
                        principalTable: "AcademicYears",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_BellScheduleSlots_BellScheduleSlotId",
                        column: x => x.BellScheduleSlotId,
                        principalTable: "BellScheduleSlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_BellScheduleSlots_BellScheduleSlotId1",
                        column: x => x.BellScheduleSlotId1,
                        principalTable: "BellScheduleSlots",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Schools_SchoolId1",
                        column: x => x.SchoolId1,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Sections_SectionId1",
                        column: x => x.SectionId1,
                        principalTable: "Sections",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Subjects_SubjectId1",
                        column: x => x.SubjectId1,
                        principalTable: "Subjects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeeklyTimetableEntries_Teachers_TeacherId1",
                        column: x => x.TeacherId1,
                        principalTable: "Teachers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicClasses_AcademicYearId",
                table: "AcademicClasses",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicClasses_SchoolId",
                table: "AcademicClasses",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicYears_ClosedByUserId",
                table: "AcademicYears",
                column: "ClosedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicYears_PublishedByUserId",
                table: "AcademicYears",
                column: "PublishedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicYears_SchoolId",
                table: "AcademicYears",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ProfilePhotoFileId",
                table: "AspNetUsers",
                column: "ProfilePhotoFileId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_AcademicYearId",
                table: "Assignments",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_SchoolId",
                table: "Assignments",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_SectionId",
                table: "Assignments",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_SubjectId",
                table: "Assignments",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_TeacherId",
                table: "Assignments",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentSubmissionAttachments_AssignmentSubmissionId",
                table: "AssignmentSubmissionAttachments",
                column: "AssignmentSubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentSubmissionAttachments_FileId",
                table: "AssignmentSubmissionAttachments",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentSubmissions_AssignmentId",
                table: "AssignmentSubmissions",
                column: "AssignmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentSubmissions_CheckedByUserId",
                table: "AssignmentSubmissions",
                column: "CheckedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentSubmissions_EnrollmentId",
                table: "AssignmentSubmissions",
                column: "EnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_AcademicYearId",
                table: "AttendanceSessions",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_BellScheduleSlotId",
                table: "AttendanceSessions",
                column: "BellScheduleSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_BellScheduleSlotId1",
                table: "AttendanceSessions",
                column: "BellScheduleSlotId1");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_SchoolId",
                table: "AttendanceSessions",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_SectionId",
                table: "AttendanceSessions",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_SubjectId",
                table: "AttendanceSessions",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_SubmittedByTeacherId",
                table: "AttendanceSessions",
                column: "SubmittedByTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_SubmittedByTeacherId1",
                table: "AttendanceSessions",
                column: "SubmittedByTeacherId1");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_TeacherId",
                table: "AttendanceSessions",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_WeeklyTimetableEntryId",
                table: "AttendanceSessions",
                column: "WeeklyTimetableEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogAccessRequests_FulfilledByUserId",
                table: "AuditLogAccessRequests",
                column: "FulfilledByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogAccessRequests_FulfilledByUserId1",
                table: "AuditLogAccessRequests",
                column: "FulfilledByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogAccessRequests_RequestedByUserId",
                table: "AuditLogAccessRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogAccessRequests_RequestedByUserId1",
                table: "AuditLogAccessRequests",
                column: "RequestedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogAccessRequests_SchoolId",
                table: "AuditLogAccessRequests",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ActorUserId",
                table: "AuditLogs",
                column: "ActorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_ActorUserId1",
                table: "AuditLogs",
                column: "ActorUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_SchoolId",
                table: "AuditLogs",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BellScheduleDays_AcademicYearId",
                table: "BellScheduleDays",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_BellScheduleDays_AcademicYearId1",
                table: "BellScheduleDays",
                column: "AcademicYearId1");

            migrationBuilder.CreateIndex(
                name: "IX_BellScheduleDays_SchoolId",
                table: "BellScheduleDays",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BellScheduleDays_SchoolId1",
                table: "BellScheduleDays",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_BellScheduleSlots_BellScheduleDayId",
                table: "BellScheduleSlots",
                column: "BellScheduleDayId");

            migrationBuilder.CreateIndex(
                name: "IX_BookIssues_BookId",
                table: "BookIssues",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BookIssues_BorrowerUserId",
                table: "BookIssues",
                column: "BorrowerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookIssues_IssuedByUserId",
                table: "BookIssues",
                column: "IssuedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookIssues_ReturnedByUserId",
                table: "BookIssues",
                column: "ReturnedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookIssues_SchoolId",
                table: "BookIssues",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BookIssues_StudentId",
                table: "BookIssues",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_BookIssues_TeacherId",
                table: "BookIssues",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_BookRenewals_BookIssueId",
                table: "BookRenewals",
                column: "BookIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_BookRenewals_RenewedByUserId",
                table: "BookRenewals",
                column: "RenewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_SchoolId",
                table: "Books",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_StateId",
                table: "Cities",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassFeeStructureItems_ClassFeeStructureId",
                table: "ClassFeeStructureItems",
                column: "ClassFeeStructureId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassFeeStructureItems_FeeHeadId",
                table: "ClassFeeStructureItems",
                column: "FeeHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassFeeStructureItems_FeeHeadId1",
                table: "ClassFeeStructureItems",
                column: "FeeHeadId1");

            migrationBuilder.CreateIndex(
                name: "IX_ClassFeeStructures_AcademicClassId",
                table: "ClassFeeStructures",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassFeeStructures_AcademicYearId",
                table: "ClassFeeStructures",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassFeeStructures_SchoolId",
                table: "ClassFeeStructures",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassTeacherAssignments_AcademicYearId",
                table: "ClassTeacherAssignments",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassTeacherAssignments_AssignedByUserId",
                table: "ClassTeacherAssignments",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassTeacherAssignments_SchoolId",
                table: "ClassTeacherAssignments",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassTeacherAssignments_SectionId",
                table: "ClassTeacherAssignments",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassTeacherAssignments_TeacherId",
                table: "ClassTeacherAssignments",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_EmailOtps_ApplicationUserId",
                table: "EmailOtps",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_AcademicClassId",
                table: "Enrollment",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_AcademicYearId",
                table: "Enrollment",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_SchoolId",
                table: "Enrollment",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_SchoolId1",
                table: "Enrollment",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_SectionId",
                table: "Enrollment",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollment_StudentId",
                table: "Enrollment",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_EventAudiences_EventId",
                table: "EventAudiences",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventMediaAudiences_EventMediaId",
                table: "EventMediaAudiences",
                column: "EventMediaId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_CreatedByUserId",
                table: "Events",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_CreatedByUserId1",
                table: "Events",
                column: "CreatedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Events_PublishedByUserId",
                table: "Events",
                column: "PublishedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_PublishedByUserId1",
                table: "Events",
                column: "PublishedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Events_SchoolId",
                table: "Events",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_EventsMedias_EventId",
                table: "EventsMedias",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventsMedias_FileId",
                table: "EventsMedias",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_EventsMedias_PublishedByUserId",
                table: "EventsMedias",
                column: "PublishedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EventsMedias_UploadedByUserId",
                table: "EventsMedias",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_AcademicYearId",
                table: "Exams",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_CreatedByUserId",
                table: "Exams",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_CreatedByUserId1",
                table: "Exams",
                column: "CreatedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_SchoolId",
                table: "Exams",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSections_ExamId",
                table: "ExamSections",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSections_FinalizedByUserId",
                table: "ExamSections",
                column: "FinalizedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSections_FinalizedByUserId1",
                table: "ExamSections",
                column: "FinalizedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSections_GradeScaleVersionId",
                table: "ExamSections",
                column: "GradeScaleVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSections_PublishedByUserId",
                table: "ExamSections",
                column: "PublishedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSections_PublishedByUserId1",
                table: "ExamSections",
                column: "PublishedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSections_SectionId",
                table: "ExamSections",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamsPapers_ExamSectionId",
                table: "ExamsPapers",
                column: "ExamSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamsPapers_FinalizedByUserId",
                table: "ExamsPapers",
                column: "FinalizedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamsPapers_FinalizedByUserId1",
                table: "ExamsPapers",
                column: "FinalizedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_ExamsPapers_ReVerifiedByUserId",
                table: "ExamsPapers",
                column: "ReVerifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamsPapers_ReVerifiedByUserId1",
                table: "ExamsPapers",
                column: "ReVerifiedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_ExamsPapers_SubjectId",
                table: "ExamsPapers",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeHeads_SchoolId",
                table: "FeeHeads",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentAllocations_FeePaymentProofId",
                table: "FeePaymentAllocations",
                column: "FeePaymentProofId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentAllocations_FeePaymentProofId1",
                table: "FeePaymentAllocations",
                column: "FeePaymentProofId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentAllocations_StudentFeeDueId",
                table: "FeePaymentAllocations",
                column: "StudentFeeDueId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentAllocations_StudentFeeDueId1",
                table: "FeePaymentAllocations",
                column: "StudentFeeDueId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_PayerUserId",
                table: "FeePaymentProofs",
                column: "PayerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_PayerUserId1",
                table: "FeePaymentProofs",
                column: "PayerUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_ReviewedByUserId",
                table: "FeePaymentProofs",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_ReviewedByUserId1",
                table: "FeePaymentProofs",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_SchoolId",
                table: "FeePaymentProofs",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_SchoolId1",
                table: "FeePaymentProofs",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_SchoolPaymentMethodId",
                table: "FeePaymentProofs",
                column: "SchoolPaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_SchoolPaymentMethodId1",
                table: "FeePaymentProofs",
                column: "SchoolPaymentMethodId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_ScreenshotFileId",
                table: "FeePaymentProofs",
                column: "ScreenshotFileId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_ScreenshotFileId1",
                table: "FeePaymentProofs",
                column: "ScreenshotFileId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_StudentId",
                table: "FeePaymentProofs",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_StudentId1",
                table: "FeePaymentProofs",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceiptReversals_FeeReceiptId",
                table: "FeeReceiptReversals",
                column: "FeeReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceiptReversals_FeeReceiptId1",
                table: "FeeReceiptReversals",
                column: "FeeReceiptId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceiptReversals_ReversedByUserId",
                table: "FeeReceiptReversals",
                column: "ReversedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceiptReversals_ReversedByUserId1",
                table: "FeeReceiptReversals",
                column: "ReversedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_AcademicYearId",
                table: "FeeReceipts",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_FeePaymentProofId",
                table: "FeeReceipts",
                column: "FeePaymentProofId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_FeePaymentProofId1",
                table: "FeeReceipts",
                column: "FeePaymentProofId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_GeneratedByUserId",
                table: "FeeReceipts",
                column: "GeneratedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_GeneratedByUserId1",
                table: "FeeReceipts",
                column: "GeneratedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_SchoolId",
                table: "FeeReceipts",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_StudentId",
                table: "FeeReceipts",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_StudentId1",
                table: "FeeReceipts",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReminderLogs_SentToUserId",
                table: "FeeReminderLogs",
                column: "SentToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReminderLogs_SentToUserId1",
                table: "FeeReminderLogs",
                column: "SentToUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReminderLogs_StudentFeeDueId",
                table: "FeeReminderLogs",
                column: "StudentFeeDueId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReminderLogs_StudentFeeDueId1",
                table: "FeeReminderLogs",
                column: "StudentFeeDueId1");

            migrationBuilder.CreateIndex(
                name: "IX_FinalGpaGradeScaleItems_GradeScaleVersionId",
                table: "FinalGpaGradeScaleItems",
                column: "GradeScaleVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeScaleVersions_AcademicYearId",
                table: "GradeScaleVersions",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeScaleVersions_LockedByUserId",
                table: "GradeScaleVersions",
                column: "LockedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeScaleVersions_SchoolId",
                table: "GradeScaleVersions",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_ApplicationUserId",
                table: "GuardianApplications",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_ApplicationUserId1",
                table: "GuardianApplications",
                column: "ApplicationUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_GuardianRelationshipTypeId",
                table: "GuardianApplications",
                column: "GuardianRelationshipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_ReviewedByUserId",
                table: "GuardianApplications",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_ReviewedByUserId1",
                table: "GuardianApplications",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_SchoolId",
                table: "GuardianApplications",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_StudentId",
                table: "GuardianApplications",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianApplications_StudentId1",
                table: "GuardianApplications",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianRelationshipTypes_SchoolId",
                table: "GuardianRelationshipTypes",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianRelationshipTypes_SchoolId1",
                table: "GuardianRelationshipTypes",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_Guardians_ApplicationUserId",
                table: "Guardians",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Guardians_ApprovedByUserId",
                table: "Guardians",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Guardians_SchoolId",
                table: "Guardians",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinkRequests_GuardianId",
                table: "GuardianStudentLinkRequests",
                column: "GuardianId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinkRequests_GuardianRelationshipTypeId",
                table: "GuardianStudentLinkRequests",
                column: "GuardianRelationshipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinkRequests_ReviewedByUserId",
                table: "GuardianStudentLinkRequests",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinkRequests_ReviewedByUserId1",
                table: "GuardianStudentLinkRequests",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinkRequests_StudentId",
                table: "GuardianStudentLinkRequests",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinkRequests_StudentId1",
                table: "GuardianStudentLinkRequests",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinks_ApprovedByUserId",
                table: "GuardianStudentLinks",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinks_ApprovedByUserId1",
                table: "GuardianStudentLinks",
                column: "ApprovedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinks_GuardianId",
                table: "GuardianStudentLinks",
                column: "GuardianId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinks_GuardianRelationshipTypeId",
                table: "GuardianStudentLinks",
                column: "GuardianRelationshipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinks_StudentId",
                table: "GuardianStudentLinks",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinks_StudentId1",
                table: "GuardianStudentLinks",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_AcademicYearId",
                table: "Holidays",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_SchoolId",
                table: "Holidays",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_AttachmentFileId",
                table: "LeaveRequests",
                column: "AttachmentFileId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_AttachmentFileId1",
                table: "LeaveRequests",
                column: "AttachmentFileId1");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_RequestedByUserId",
                table: "LeaveRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_RequestedByUserId1",
                table: "LeaveRequests",
                column: "RequestedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_ReviewedByUserId",
                table: "LeaveRequests",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_ReviewedByUserId1",
                table: "LeaveRequests",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_SchoolId",
                table: "LeaveRequests",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_StudentId",
                table: "LeaveRequests",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_StudentId1",
                table: "LeaveRequests",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_TeacherId",
                table: "LeaveRequests",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_TeacherId1",
                table: "LeaveRequests",
                column: "TeacherId1");

            migrationBuilder.CreateIndex(
                name: "IX_LibraryReminders_BookIssueId",
                table: "LibraryReminders",
                column: "BookIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_LibraryReminders_SentToUserId",
                table: "LibraryReminders",
                column: "SentToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Notices_PublishedByUserId",
                table: "Notices",
                column: "PublishedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Notices_PublishedByUserId1",
                table: "Notices",
                column: "PublishedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Notices_SchoolId",
                table: "Notices",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_NoticesAttachment_FileId",
                table: "NoticesAttachment",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_NoticesAttachment_FileId1",
                table: "NoticesAttachment",
                column: "FileId1");

            migrationBuilder.CreateIndex(
                name: "IX_NoticesAttachment_NoticeId",
                table: "NoticesAttachment",
                column: "NoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_NoticesAttachment_NoticeId1",
                table: "NoticesAttachment",
                column: "NoticeId1");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ApplicationUserId",
                table: "Notifications",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ApplicationUserId1",
                table: "Notifications",
                column: "ApplicationUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SchoolId",
                table: "Notifications",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_SchoolId1",
                table: "Notifications",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_PasswordResetHistories_ApplicationUserId",
                table: "PasswordResetHistories",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_FromEnrollmentId",
                table: "PromotionRecords",
                column: "FromEnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_FromEnrollmentId1",
                table: "PromotionRecords",
                column: "FromEnrollmentId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_PromotedByUserId",
                table: "PromotionRecords",
                column: "PromotedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_PromotedByUserId1",
                table: "PromotionRecords",
                column: "PromotedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_SchoolId",
                table: "PromotionRecords",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_SchoolId1",
                table: "PromotionRecords",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_StudentId",
                table: "PromotionRecords",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_StudentId1",
                table: "PromotionRecords",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_ToAcademicClassId",
                table: "PromotionRecords",
                column: "ToAcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_ToAcademicClassId1",
                table: "PromotionRecords",
                column: "ToAcademicClassId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_ToAcademicYearId",
                table: "PromotionRecords",
                column: "ToAcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_ToAcademicYearId1",
                table: "PromotionRecords",
                column: "ToAcademicYearId1");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_ToSectionId",
                table: "PromotionRecords",
                column: "ToSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_PromotionRecords_ToSectionId1",
                table: "PromotionRecords",
                column: "ToSectionId1");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_ApplicationUserId",
                table: "RefreshTokens",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdminRequests_RequestedByUserId",
                table: "SchoolAdminRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdminRequests_RequestedByUserId1",
                table: "SchoolAdminRequests",
                column: "RequestedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdminRequests_ReviewedByUserId",
                table: "SchoolAdminRequests",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdminRequests_ReviewedByUserId1",
                table: "SchoolAdminRequests",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdminRequests_SchoolId",
                table: "SchoolAdminRequests",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdminRequests_SchoolId1",
                table: "SchoolAdminRequests",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdmins_ApplicationUserId",
                table: "SchoolAdmins",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdmins_ApprovedByUserId",
                table: "SchoolAdmins",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolAdmins_SchoolId",
                table: "SchoolAdmins",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolCodeChangeRequests_RequestedByUserId",
                table: "SchoolCodeChangeRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolCodeChangeRequests_RequestedByUserId1",
                table: "SchoolCodeChangeRequests",
                column: "RequestedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolCodeChangeRequests_ReviewedByUserId",
                table: "SchoolCodeChangeRequests",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolCodeChangeRequests_ReviewedByUserId1",
                table: "SchoolCodeChangeRequests",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolCodeChangeRequests_SchoolId",
                table: "SchoolCodeChangeRequests",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolCodeChangeRequests_SchoolId1",
                table: "SchoolCodeChangeRequests",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolDocuments_FileId",
                table: "SchoolDocuments",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolDocuments_FileId1",
                table: "SchoolDocuments",
                column: "FileId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolDocuments_SchoolId",
                table: "SchoolDocuments",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolDocuments_SchoolId1",
                table: "SchoolDocuments",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPaymentMethods_QrFileId",
                table: "SchoolPaymentMethods",
                column: "QrFileId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPaymentMethods_QrFileId1",
                table: "SchoolPaymentMethods",
                column: "QrFileId1");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPaymentMethods_SchoolId",
                table: "SchoolPaymentMethods",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPaymentMethods_SchoolId1",
                table: "SchoolPaymentMethods",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_CityId",
                table: "Schools",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_CountryId",
                table: "Schools",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_LogoFileId",
                table: "Schools",
                column: "LogoFileId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_PublicId",
                table: "Schools",
                column: "PublicId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schools_StateId",
                table: "Schools",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_VerifiedByUserId",
                table: "Schools",
                column: "VerifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_AcademicClassId",
                table: "Sections",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_AcademicYearId",
                table: "Sections",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_SchoolId",
                table: "Sections",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_States_CountryId",
                table: "States",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_StoredFiles_SchoolId",
                table: "StoredFiles",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StoredFiles_UploadedByUserId",
                table: "StoredFiles",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_AcademicClassId",
                table: "StudentApplications",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_AcademicClassId1",
                table: "StudentApplications",
                column: "AcademicClassId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_AcademicYearId",
                table: "StudentApplications",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_AcademicYearId1",
                table: "StudentApplications",
                column: "AcademicYearId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_ApplicationUserId",
                table: "StudentApplications",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_ApplicationUserId1",
                table: "StudentApplications",
                column: "ApplicationUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_ReviewedByUserId",
                table: "StudentApplications",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_ReviewedByUserId1",
                table: "StudentApplications",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_SchoolId",
                table: "StudentApplications",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_SchoolId1",
                table: "StudentApplications",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendanceRecords_AttendanceSessionId",
                table: "StudentAttendanceRecords",
                column: "AttendanceSessionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendanceRecords_EnrollmentId",
                table: "StudentAttendanceRecords",
                column: "EnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendanceRecords_MarkedByUserId",
                table: "StudentAttendanceRecords",
                column: "MarkedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExamMarks_EnrollmentId",
                table: "StudentExamMarks",
                column: "EnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExamMarks_ExamPaperId",
                table: "StudentExamMarks",
                column: "ExamPaperId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_AcademicYearId",
                table: "StudentFeeDues",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_EnrollmentId",
                table: "StudentFeeDues",
                column: "EnrollmentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_EnrollmentId1",
                table: "StudentFeeDues",
                column: "EnrollmentId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_FeeHeadId",
                table: "StudentFeeDues",
                column: "FeeHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_FeeHeadId1",
                table: "StudentFeeDues",
                column: "FeeHeadId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_SchoolId",
                table: "StudentFeeDues",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_StudentId",
                table: "StudentFeeDues",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_StudentId1",
                table: "StudentFeeDues",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterialAttachments_FileId",
                table: "StudentMaterialAttachments",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterialAttachments_FileId1",
                table: "StudentMaterialAttachments",
                column: "FileId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterialAttachments_StudyMaterialId",
                table: "StudentMaterialAttachments",
                column: "StudyMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterialAttachments_StudyMaterialId1",
                table: "StudentMaterialAttachments",
                column: "StudyMaterialId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterials_PublishedByUserId",
                table: "StudentMaterials",
                column: "PublishedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterials_PublishedByUserId1",
                table: "StudentMaterials",
                column: "PublishedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterials_SchoolId",
                table: "StudentMaterials",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterials_SchoolId1",
                table: "StudentMaterials",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ApplicationUserId",
                table: "Students",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_ApprovedByUserId",
                table: "Students",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_SchoolId",
                table: "Students",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectGradeScaleItems_GradeScaleVersionId",
                table: "SubjectGradeScaleItems",
                column: "GradeScaleVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_AcademicClassId",
                table: "Subjects",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_AcademicClassId1",
                table: "Subjects",
                column: "AcademicClassId1");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_AcademicYearId",
                table: "Subjects",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjects_SchoolId",
                table: "Subjects",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplications_ApplicationUserId",
                table: "TeacherApplications",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplications_ApplicationUserId1",
                table: "TeacherApplications",
                column: "ApplicationUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplications_ReviewedByUserId",
                table: "TeacherApplications",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplications_ReviewedByUserId1",
                table: "TeacherApplications",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplications_SchoolId",
                table: "TeacherApplications",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherApplications_SchoolId1",
                table: "TeacherApplications",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_ApplicationUserId",
                table: "Teachers",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_ApprovedByUserId",
                table: "Teachers",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_SchoolId",
                table: "Teachers",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_AcademicYearId",
                table: "TeacherSubjectAssignments",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_AssignedByUserId",
                table: "TeacherSubjectAssignments",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_SchoolId",
                table: "TeacherSubjectAssignments",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_SectionId_SubjectId",
                table: "TeacherSubjectAssignments",
                columns: new[] { "SectionId", "SubjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_SubjectId",
                table: "TeacherSubjectAssignments",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_TeacherId",
                table: "TeacherSubjectAssignments",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDeviceTokens_ApplicationUserId",
                table: "UserDeviceTokens",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPreferences_ApplicationUserId",
                table: "UserPreferences",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_AcademicYearId",
                table: "WeeklyTimetableEntries",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_AcademicYearId1",
                table: "WeeklyTimetableEntries",
                column: "AcademicYearId1");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_BellScheduleSlotId",
                table: "WeeklyTimetableEntries",
                column: "BellScheduleSlotId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_BellScheduleSlotId1",
                table: "WeeklyTimetableEntries",
                column: "BellScheduleSlotId1");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_SchoolId",
                table: "WeeklyTimetableEntries",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_SchoolId1",
                table: "WeeklyTimetableEntries",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_SectionId",
                table: "WeeklyTimetableEntries",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_SectionId1",
                table: "WeeklyTimetableEntries",
                column: "SectionId1");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_SubjectId",
                table: "WeeklyTimetableEntries",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_SubjectId1",
                table: "WeeklyTimetableEntries",
                column: "SubjectId1");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_TeacherId",
                table: "WeeklyTimetableEntries",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_TeacherId1",
                table: "WeeklyTimetableEntries",
                column: "TeacherId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicClasses_AcademicYears_AcademicYearId",
                table: "AcademicClasses",
                column: "AcademicYearId",
                principalTable: "AcademicYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicClasses_Schools_SchoolId",
                table: "AcademicClasses",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicYears_AspNetUsers_ClosedByUserId",
                table: "AcademicYears",
                column: "ClosedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicYears_AspNetUsers_PublishedByUserId",
                table: "AcademicYears",
                column: "PublishedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicYears_Schools_SchoolId",
                table: "AcademicYears",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_StoredFiles_ProfilePhotoFileId",
                table: "AspNetUsers",
                column: "ProfilePhotoFileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Schools_SchoolId",
                table: "Assignments",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Sections_SectionId",
                table: "Assignments",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Subjects_SubjectId",
                table: "Assignments",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Teachers_TeacherId",
                table: "Assignments",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssignmentSubmissionAttachments_AssignmentSubmissions_AssignmentSubmissionId",
                table: "AssignmentSubmissionAttachments",
                column: "AssignmentSubmissionId",
                principalTable: "AssignmentSubmissions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssignmentSubmissionAttachments_StoredFiles_FileId",
                table: "AssignmentSubmissionAttachments",
                column: "FileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AssignmentSubmissions_Enrollment_EnrollmentId",
                table: "AssignmentSubmissions",
                column: "EnrollmentId",
                principalTable: "Enrollment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_BellScheduleSlots_BellScheduleSlotId",
                table: "AttendanceSessions",
                column: "BellScheduleSlotId",
                principalTable: "BellScheduleSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_BellScheduleSlots_BellScheduleSlotId1",
                table: "AttendanceSessions",
                column: "BellScheduleSlotId1",
                principalTable: "BellScheduleSlots",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_Schools_SchoolId",
                table: "AttendanceSessions",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_Sections_SectionId",
                table: "AttendanceSessions",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_Subjects_SubjectId",
                table: "AttendanceSessions",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_Teachers_TeacherId",
                table: "AttendanceSessions",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_WeeklyTimetableEntries_WeeklyTimetableEntryId",
                table: "AttendanceSessions",
                column: "WeeklyTimetableEntryId",
                principalTable: "WeeklyTimetableEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogAccessRequests_Schools_SchoolId",
                table: "AuditLogAccessRequests",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Schools_SchoolId",
                table: "AuditLogs",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BellScheduleDays_Schools_SchoolId",
                table: "BellScheduleDays",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BellScheduleDays_Schools_SchoolId1",
                table: "BellScheduleDays",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Books_BookId",
                table: "BookIssues",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Schools_SchoolId",
                table: "BookIssues",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Students_StudentId",
                table: "BookIssues",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BookIssues_Teachers_TeacherId",
                table: "BookIssues",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Schools_SchoolId",
                table: "Books",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassFeeStructureItems_ClassFeeStructures_ClassFeeStructureId",
                table: "ClassFeeStructureItems",
                column: "ClassFeeStructureId",
                principalTable: "ClassFeeStructures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassFeeStructureItems_FeeHeads_FeeHeadId",
                table: "ClassFeeStructureItems",
                column: "FeeHeadId",
                principalTable: "FeeHeads",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassFeeStructureItems_FeeHeads_FeeHeadId1",
                table: "ClassFeeStructureItems",
                column: "FeeHeadId1",
                principalTable: "FeeHeads",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassFeeStructures_Schools_SchoolId",
                table: "ClassFeeStructures",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassTeacherAssignments_Schools_SchoolId",
                table: "ClassTeacherAssignments",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassTeacherAssignments_Sections_SectionId",
                table: "ClassTeacherAssignments",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassTeacherAssignments_Teachers_TeacherId",
                table: "ClassTeacherAssignments",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollment_Schools_SchoolId",
                table: "Enrollment",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollment_Schools_SchoolId1",
                table: "Enrollment",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollment_Sections_SectionId",
                table: "Enrollment",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollment_Students_StudentId",
                table: "Enrollment",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventAudiences_Events_EventId",
                table: "EventAudiences",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventMediaAudiences_EventsMedias_EventMediaId",
                table: "EventMediaAudiences",
                column: "EventMediaId",
                principalTable: "EventsMedias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Schools_SchoolId",
                table: "Events",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventsMedias_StoredFiles_FileId",
                table: "EventsMedias",
                column: "FileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Exams_Schools_SchoolId",
                table: "Exams",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExamSections_GradeScaleVersions_GradeScaleVersionId",
                table: "ExamSections",
                column: "GradeScaleVersionId",
                principalTable: "GradeScaleVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExamSections_Sections_SectionId",
                table: "ExamSections",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExamsPapers_Subjects_SubjectId",
                table: "ExamsPapers",
                column: "SubjectId",
                principalTable: "Subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeeHeads_Schools_SchoolId",
                table: "FeeHeads",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentAllocations_FeePaymentProofs_FeePaymentProofId",
                table: "FeePaymentAllocations",
                column: "FeePaymentProofId",
                principalTable: "FeePaymentProofs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentAllocations_FeePaymentProofs_FeePaymentProofId1",
                table: "FeePaymentAllocations",
                column: "FeePaymentProofId1",
                principalTable: "FeePaymentProofs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentAllocations_StudentFeeDues_StudentFeeDueId",
                table: "FeePaymentAllocations",
                column: "StudentFeeDueId",
                principalTable: "StudentFeeDues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentAllocations_StudentFeeDues_StudentFeeDueId1",
                table: "FeePaymentAllocations",
                column: "StudentFeeDueId1",
                principalTable: "StudentFeeDues",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_SchoolPaymentMethods_SchoolPaymentMethodId",
                table: "FeePaymentProofs",
                column: "SchoolPaymentMethodId",
                principalTable: "SchoolPaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_SchoolPaymentMethods_SchoolPaymentMethodId1",
                table: "FeePaymentProofs",
                column: "SchoolPaymentMethodId1",
                principalTable: "SchoolPaymentMethods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_Schools_SchoolId",
                table: "FeePaymentProofs",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_Schools_SchoolId1",
                table: "FeePaymentProofs",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_StoredFiles_ScreenshotFileId",
                table: "FeePaymentProofs",
                column: "ScreenshotFileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_StoredFiles_ScreenshotFileId1",
                table: "FeePaymentProofs",
                column: "ScreenshotFileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_Students_StudentId",
                table: "FeePaymentProofs",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_Students_StudentId1",
                table: "FeePaymentProofs",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceiptReversals_FeeReceipts_FeeReceiptId",
                table: "FeeReceiptReversals",
                column: "FeeReceiptId",
                principalTable: "FeeReceipts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceiptReversals_FeeReceipts_FeeReceiptId1",
                table: "FeeReceiptReversals",
                column: "FeeReceiptId1",
                principalTable: "FeeReceipts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceipts_Schools_SchoolId",
                table: "FeeReceipts",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceipts_Students_StudentId",
                table: "FeeReceipts",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceipts_Students_StudentId1",
                table: "FeeReceipts",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReminderLogs_StudentFeeDues_StudentFeeDueId",
                table: "FeeReminderLogs",
                column: "StudentFeeDueId",
                principalTable: "StudentFeeDues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReminderLogs_StudentFeeDues_StudentFeeDueId1",
                table: "FeeReminderLogs",
                column: "StudentFeeDueId1",
                principalTable: "StudentFeeDues",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FinalGpaGradeScaleItems_GradeScaleVersions_GradeScaleVersionId",
                table: "FinalGpaGradeScaleItems",
                column: "GradeScaleVersionId",
                principalTable: "GradeScaleVersions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GradeScaleVersions_Schools_SchoolId",
                table: "GradeScaleVersions",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianApplications_GuardianRelationshipTypes_GuardianRelationshipTypeId",
                table: "GuardianApplications",
                column: "GuardianRelationshipTypeId",
                principalTable: "GuardianRelationshipTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianApplications_Schools_SchoolId",
                table: "GuardianApplications",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianApplications_Students_StudentId",
                table: "GuardianApplications",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianApplications_Students_StudentId1",
                table: "GuardianApplications",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianRelationshipTypes_Schools_SchoolId",
                table: "GuardianRelationshipTypes",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianRelationshipTypes_Schools_SchoolId1",
                table: "GuardianRelationshipTypes",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Guardians_Schools_SchoolId",
                table: "Guardians",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianStudentLinkRequests_Students_StudentId",
                table: "GuardianStudentLinkRequests",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianStudentLinkRequests_Students_StudentId1",
                table: "GuardianStudentLinkRequests",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianStudentLinks_Students_StudentId",
                table: "GuardianStudentLinks",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianStudentLinks_Students_StudentId1",
                table: "GuardianStudentLinks",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Holidays_Schools_SchoolId",
                table: "Holidays",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_Schools_SchoolId",
                table: "LeaveRequests",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_StoredFiles_AttachmentFileId",
                table: "LeaveRequests",
                column: "AttachmentFileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_StoredFiles_AttachmentFileId1",
                table: "LeaveRequests",
                column: "AttachmentFileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_Students_StudentId",
                table: "LeaveRequests",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_Students_StudentId1",
                table: "LeaveRequests",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_Teachers_TeacherId",
                table: "LeaveRequests",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_Teachers_TeacherId1",
                table: "LeaveRequests",
                column: "TeacherId1",
                principalTable: "Teachers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Notices_Schools_SchoolId",
                table: "Notices",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NoticesAttachment_StoredFiles_FileId",
                table: "NoticesAttachment",
                column: "FileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NoticesAttachment_StoredFiles_FileId1",
                table: "NoticesAttachment",
                column: "FileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Schools_SchoolId",
                table: "Notifications",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Schools_SchoolId1",
                table: "Notifications",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionRecords_Schools_SchoolId",
                table: "PromotionRecords",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionRecords_Schools_SchoolId1",
                table: "PromotionRecords",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionRecords_Sections_ToSectionId",
                table: "PromotionRecords",
                column: "ToSectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionRecords_Sections_ToSectionId1",
                table: "PromotionRecords",
                column: "ToSectionId1",
                principalTable: "Sections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionRecords_Students_StudentId",
                table: "PromotionRecords",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PromotionRecords_Students_StudentId1",
                table: "PromotionRecords",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolAdminRequests_Schools_SchoolId",
                table: "SchoolAdminRequests",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolAdminRequests_Schools_SchoolId1",
                table: "SchoolAdminRequests",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolAdmins_Schools_SchoolId",
                table: "SchoolAdmins",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolCodeChangeRequests_Schools_SchoolId",
                table: "SchoolCodeChangeRequests",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolCodeChangeRequests_Schools_SchoolId1",
                table: "SchoolCodeChangeRequests",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolDocuments_Schools_SchoolId",
                table: "SchoolDocuments",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolDocuments_Schools_SchoolId1",
                table: "SchoolDocuments",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolDocuments_StoredFiles_FileId",
                table: "SchoolDocuments",
                column: "FileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolDocuments_StoredFiles_FileId1",
                table: "SchoolDocuments",
                column: "FileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolPaymentMethods_Schools_SchoolId",
                table: "SchoolPaymentMethods",
                column: "SchoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolPaymentMethods_Schools_SchoolId1",
                table: "SchoolPaymentMethods",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolPaymentMethods_StoredFiles_QrFileId",
                table: "SchoolPaymentMethods",
                column: "QrFileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolPaymentMethods_StoredFiles_QrFileId1",
                table: "SchoolPaymentMethods",
                column: "QrFileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Schools_StoredFiles_LogoFileId",
                table: "Schools",
                column: "LogoFileId",
                principalTable: "StoredFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StoredFiles_Schools_SchoolId",
                table: "StoredFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_StoredFiles_AspNetUsers_UploadedByUserId",
                table: "StoredFiles");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AssignmentSubmissionAttachments");

            migrationBuilder.DropTable(
                name: "AuditLogAccessRequests");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "BookRenewals");

            migrationBuilder.DropTable(
                name: "ClassFeeStructureItems");

            migrationBuilder.DropTable(
                name: "ClassTeacherAssignments");

            migrationBuilder.DropTable(
                name: "EmailOtps");

            migrationBuilder.DropTable(
                name: "EventAudiences");

            migrationBuilder.DropTable(
                name: "EventMediaAudiences");

            migrationBuilder.DropTable(
                name: "FeePaymentAllocations");

            migrationBuilder.DropTable(
                name: "FeeReceiptReversals");

            migrationBuilder.DropTable(
                name: "FeeReminderLogs");

            migrationBuilder.DropTable(
                name: "FinalGpaGradeScaleItems");

            migrationBuilder.DropTable(
                name: "GuardianApplications");

            migrationBuilder.DropTable(
                name: "GuardianStudentLinkRequests");

            migrationBuilder.DropTable(
                name: "GuardianStudentLinks");

            migrationBuilder.DropTable(
                name: "Holidays");

            migrationBuilder.DropTable(
                name: "LeaveRequests");

            migrationBuilder.DropTable(
                name: "LibraryReminders");

            migrationBuilder.DropTable(
                name: "NoticesAttachment");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "PasswordResetHistories");

            migrationBuilder.DropTable(
                name: "PromotionRecords");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "SchoolAdminRequests");

            migrationBuilder.DropTable(
                name: "SchoolAdmins");

            migrationBuilder.DropTable(
                name: "SchoolCodeChangeRequests");

            migrationBuilder.DropTable(
                name: "SchoolDocuments");

            migrationBuilder.DropTable(
                name: "StudentApplications");

            migrationBuilder.DropTable(
                name: "StudentAttendanceRecords");

            migrationBuilder.DropTable(
                name: "StudentExamMarks");

            migrationBuilder.DropTable(
                name: "StudentMaterialAttachments");

            migrationBuilder.DropTable(
                name: "SubjectGradeScaleItems");

            migrationBuilder.DropTable(
                name: "TeacherApplications");

            migrationBuilder.DropTable(
                name: "TeacherSubjectAssignments");

            migrationBuilder.DropTable(
                name: "UserDeviceTokens");

            migrationBuilder.DropTable(
                name: "UserPreferences");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AssignmentSubmissions");

            migrationBuilder.DropTable(
                name: "ClassFeeStructures");

            migrationBuilder.DropTable(
                name: "EventsMedias");

            migrationBuilder.DropTable(
                name: "FeeReceipts");

            migrationBuilder.DropTable(
                name: "StudentFeeDues");

            migrationBuilder.DropTable(
                name: "GuardianRelationshipTypes");

            migrationBuilder.DropTable(
                name: "Guardians");

            migrationBuilder.DropTable(
                name: "BookIssues");

            migrationBuilder.DropTable(
                name: "Notices");

            migrationBuilder.DropTable(
                name: "AttendanceSessions");

            migrationBuilder.DropTable(
                name: "ExamsPapers");

            migrationBuilder.DropTable(
                name: "StudentMaterials");

            migrationBuilder.DropTable(
                name: "Assignments");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "FeePaymentProofs");

            migrationBuilder.DropTable(
                name: "Enrollment");

            migrationBuilder.DropTable(
                name: "FeeHeads");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "WeeklyTimetableEntries");

            migrationBuilder.DropTable(
                name: "ExamSections");

            migrationBuilder.DropTable(
                name: "SchoolPaymentMethods");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "BellScheduleSlots");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "Teachers");

            migrationBuilder.DropTable(
                name: "Exams");

            migrationBuilder.DropTable(
                name: "GradeScaleVersions");

            migrationBuilder.DropTable(
                name: "Sections");

            migrationBuilder.DropTable(
                name: "BellScheduleDays");

            migrationBuilder.DropTable(
                name: "AcademicClasses");

            migrationBuilder.DropTable(
                name: "AcademicYears");

            migrationBuilder.DropTable(
                name: "Schools");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "States");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "StoredFiles");
        }
    }
}
