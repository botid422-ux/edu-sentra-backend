using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class newrel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WeeklyTimetableEntries_Subjects_SubjectId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_WeeklyTimetableEntries_Teachers_TeacherId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropIndex(
                name: "IX_WeeklyTimetableEntries_SubjectId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropIndex(
                name: "IX_WeeklyTimetableEntries_TeacherId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropColumn(
                name: "SubjectId1",
                table: "WeeklyTimetableEntries");

            migrationBuilder.DropColumn(
                name: "TeacherId1",
                table: "WeeklyTimetableEntries");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubjectId1",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherId1",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_SubjectId1",
                table: "WeeklyTimetableEntries",
                column: "SubjectId1");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTimetableEntries_TeacherId1",
                table: "WeeklyTimetableEntries",
                column: "TeacherId1");

            migrationBuilder.AddForeignKey(
                name: "FK_WeeklyTimetableEntries_Subjects_SubjectId1",
                table: "WeeklyTimetableEntries",
                column: "SubjectId1",
                principalTable: "Subjects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WeeklyTimetableEntries_Teachers_TeacherId1",
                table: "WeeklyTimetableEntries",
                column: "TeacherId1",
                principalTable: "Teachers",
                principalColumn: "Id");
        }
    }
}
