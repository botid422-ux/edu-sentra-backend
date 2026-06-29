using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb5435 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeePaymentProofs_AspNetUsers_PayerUserId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropForeignKey(
                name: "FK_FeePaymentProofs_AspNetUsers_ReviewedByUserId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropForeignKey(
                name: "FK_FeePaymentProofs_SchoolPaymentMethods_SchoolPaymentMethodId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropForeignKey(
                name: "FK_FeePaymentProofs_Schools_SchoolId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropForeignKey(
                name: "FK_FeePaymentProofs_StoredFiles_ScreenshotFileId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropForeignKey(
                name: "FK_FeePaymentProofs_Students_StudentId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeDues_Enrollment_EnrollmentId1",
                table: "StudentFeeDues");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentFeeDues_Students_StudentId1",
                table: "StudentFeeDues");

            migrationBuilder.DropIndex(
                name: "IX_StudentFeeDues_EnrollmentId1",
                table: "StudentFeeDues");

            migrationBuilder.DropIndex(
                name: "IX_StudentFeeDues_StudentId1",
                table: "StudentFeeDues");

            migrationBuilder.DropIndex(
                name: "IX_FeePaymentProofs_PayerUserId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropIndex(
                name: "IX_FeePaymentProofs_ReviewedByUserId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropIndex(
                name: "IX_FeePaymentProofs_SchoolId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropIndex(
                name: "IX_FeePaymentProofs_SchoolPaymentMethodId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropIndex(
                name: "IX_FeePaymentProofs_ScreenshotFileId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropIndex(
                name: "IX_FeePaymentProofs_StudentId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropColumn(
                name: "EnrollmentId1",
                table: "StudentFeeDues");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "StudentFeeDues");

            migrationBuilder.DropColumn(
                name: "PayerUserId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropColumn(
                name: "SchoolId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropColumn(
                name: "SchoolPaymentMethodId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropColumn(
                name: "ScreenshotFileId1",
                table: "FeePaymentProofs");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "FeePaymentProofs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EnrollmentId1",
                table: "StudentFeeDues",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentId1",
                table: "StudentFeeDues",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayerUserId1",
                table: "FeePaymentProofs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewedByUserId1",
                table: "FeePaymentProofs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolId1",
                table: "FeePaymentProofs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolPaymentMethodId1",
                table: "FeePaymentProofs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScreenshotFileId1",
                table: "FeePaymentProofs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentId1",
                table: "FeePaymentProofs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_EnrollmentId1",
                table: "StudentFeeDues",
                column: "EnrollmentId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeDues_StudentId1",
                table: "StudentFeeDues",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_PayerUserId1",
                table: "FeePaymentProofs",
                column: "PayerUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_ReviewedByUserId1",
                table: "FeePaymentProofs",
                column: "ReviewedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_SchoolId1",
                table: "FeePaymentProofs",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_SchoolPaymentMethodId1",
                table: "FeePaymentProofs",
                column: "SchoolPaymentMethodId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_ScreenshotFileId1",
                table: "FeePaymentProofs",
                column: "ScreenshotFileId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentProofs_StudentId1",
                table: "FeePaymentProofs",
                column: "StudentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_AspNetUsers_PayerUserId1",
                table: "FeePaymentProofs",
                column: "PayerUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_AspNetUsers_ReviewedByUserId1",
                table: "FeePaymentProofs",
                column: "ReviewedByUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_SchoolPaymentMethods_SchoolPaymentMethodId1",
                table: "FeePaymentProofs",
                column: "SchoolPaymentMethodId1",
                principalTable: "SchoolPaymentMethods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_Schools_SchoolId1",
                table: "FeePaymentProofs",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_StoredFiles_ScreenshotFileId1",
                table: "FeePaymentProofs",
                column: "ScreenshotFileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeePaymentProofs_Students_StudentId1",
                table: "FeePaymentProofs",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeDues_Enrollment_EnrollmentId1",
                table: "StudentFeeDues",
                column: "EnrollmentId1",
                principalTable: "Enrollment",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFeeDues_Students_StudentId1",
                table: "StudentFeeDues",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");
        }
    }
}
