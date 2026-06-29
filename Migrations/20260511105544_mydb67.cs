using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb67 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GuardianStudentLinks_Students_StudentId1",
                table: "GuardianStudentLinks");

            migrationBuilder.DropIndex(
                name: "IX_GuardianStudentLinks_StudentId1",
                table: "GuardianStudentLinks");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "GuardianStudentLinks");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StudentId1",
                table: "GuardianStudentLinks",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GuardianStudentLinks_StudentId1",
                table: "GuardianStudentLinks",
                column: "StudentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_GuardianStudentLinks_Students_StudentId1",
                table: "GuardianStudentLinks",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");
        }
    }
}
