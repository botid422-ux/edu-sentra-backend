using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddAcademicClassIdAndNullableSectionId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceSessions_Sections_SectionId",
                table: "AttendanceSessions");

            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "AcademicClassId",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicClassId1",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Holidays",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "AttendanceSessions",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "AcademicClassId",
                table: "AttendanceSessions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicClassId1",
                table: "AttendanceSessions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_AcademicClassId",
                table: "WeeklyTimetableEntries",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_AcademicClassId1",
                table: "WeeklyTimetableEntries",
                column: "AcademicClassId1");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_AcademicClassId",
                table: "AttendanceSessions",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceSessions_AcademicClassId1",
                table: "AttendanceSessions",
                column: "AcademicClassId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_AcademicClasses_AcademicClassId",
                table: "AttendanceSessions",
                column: "AcademicClassId",
                principalTable: "AcademicClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_AcademicClasses_AcademicClassId1",
                table: "AttendanceSessions",
                column: "AcademicClassId1",
                principalTable: "AcademicClasses",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_Sections_SectionId",
                table: "AttendanceSessions",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WeeklyTimetableEntries_AcademicClasses_AcademicClassId",
                table: "WeeklyTimetableEntries",
                column: "AcademicClassId",
                principalTable: "AcademicClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WeeklyTimetableEntries_AcademicClasses_AcademicClassId1",
                table: "WeeklyTimetableEntries",
                column: "AcademicClassId1",
                principalTable: "AcademicClasses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceSessions_AcademicClasses_AcademicClassId",
                table: "AttendanceSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceSessions_AcademicClasses_AcademicClassId1",
                table: "AttendanceSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceSessions_Sections_SectionId",
                table: "AttendanceSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_WeeklyTimetableEntries_AcademicClasses_AcademicClassId",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_WeeklyTimetableEntries_AcademicClasses_AcademicClassId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropIndex(
                name: "IX_WeeklyTimetableEntries_AcademicClassId",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropIndex(
                name: "IX_WeeklyTimetableEntries_AcademicClassId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceSessions_AcademicClassId",
                table: "AttendanceSessions");

            migrationBuilder.DropIndex(
                name: "IX_AttendanceSessions_AcademicClassId1",
                table: "AttendanceSessions");

            migrationBuilder.DropColumn(
                name: "AcademicClassId",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropColumn(
                name: "AcademicClassId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Holidays");

            migrationBuilder.DropColumn(
                name: "AcademicClassId",
                table: "AttendanceSessions");

            migrationBuilder.DropColumn(
                name: "AcademicClassId1",
                table: "AttendanceSessions");

            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "AttendanceSessions",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceSessions_Sections_SectionId",
                table: "AttendanceSessions",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
