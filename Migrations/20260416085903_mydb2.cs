using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSubjectAssignments_Sections_SectionId",
                table: "TeacherSubjectAssignments");

            migrationBuilder.DropIndex(
                name: "IX_TeacherSubjectAssignments_SectionId_SubjectId",
                table: "TeacherSubjectAssignments");

            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "TeacherSubjectAssignments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "AcademicClassId",
                table: "TeacherSubjectAssignments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_AcademicClassId",
                table: "TeacherSubjectAssignments",
                column: "AcademicClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_SectionId_SubjectId",
                table: "TeacherSubjectAssignments",
                columns: new[] { "SectionId", "SubjectId" },
                unique: true,
                filter: "[SectionId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSubjectAssignments_AcademicClasses_AcademicClassId",
                table: "TeacherSubjectAssignments",
                column: "AcademicClassId",
                principalTable: "AcademicClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSubjectAssignments_Sections_SectionId",
                table: "TeacherSubjectAssignments",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSubjectAssignments_AcademicClasses_AcademicClassId",
                table: "TeacherSubjectAssignments");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSubjectAssignments_Sections_SectionId",
                table: "TeacherSubjectAssignments");

            migrationBuilder.DropIndex(
                name: "IX_TeacherSubjectAssignments_AcademicClassId",
                table: "TeacherSubjectAssignments");

            migrationBuilder.DropIndex(
                name: "IX_TeacherSubjectAssignments_SectionId_SubjectId",
                table: "TeacherSubjectAssignments");

            migrationBuilder.DropColumn(
                name: "AcademicClassId",
                table: "TeacherSubjectAssignments");

            migrationBuilder.AlterColumn<string>(
                name: "SectionId",
                table: "TeacherSubjectAssignments",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjectAssignments_SectionId_SubjectId",
                table: "TeacherSubjectAssignments",
                columns: new[] { "SectionId", "SubjectId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSubjectAssignments_Sections_SectionId",
                table: "TeacherSubjectAssignments",
                column: "SectionId",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
