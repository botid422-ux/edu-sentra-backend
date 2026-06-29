using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class MakeAcademicClassIdRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE w
                SET w.AcademicClassId = s.AcademicClassId
                FROM WeeklyTimetableEntries w
                INNER JOIN Sections s ON s.Id = w.SectionId
                WHERE w.AcademicClassId IS NULL
            ");

            migrationBuilder.AlterColumn<string>(
                name: "AcademicClassId",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AcademicClassId",
                table: "WeeklyTimetableEntries",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
