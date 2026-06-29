using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddAcademicClassIdToAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "Assignments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "AcademicClassId",
                table: "Assignments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_AcademicClassId",
                table: "Assignments",
                column: "AcademicClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_AcademicClasses_AcademicClassId",
                table: "Assignments",
                column: "AcademicClassId",
                principalTable: "AcademicClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_AcademicClasses_AcademicClassId",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_AcademicClassId",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "AcademicClassId",
                table: "Assignments");

            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "Assignments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
