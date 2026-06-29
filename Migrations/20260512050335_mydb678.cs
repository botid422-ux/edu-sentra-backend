using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb678 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SchoolPaymentMethods_StoredFiles_QrFileId1",
                table: "SchoolPaymentMethods");

            migrationBuilder.DropIndex(
                name: "IX_SchoolPaymentMethods_QrFileId1",
                table: "SchoolPaymentMethods");

            migrationBuilder.DropColumn(
                name: "QrFileId1",
                table: "SchoolPaymentMethods");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QrFileId1",
                table: "SchoolPaymentMethods",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolPaymentMethods_QrFileId1",
                table: "SchoolPaymentMethods",
                column: "QrFileId1");

            migrationBuilder.AddForeignKey(
                name: "FK_SchoolPaymentMethods_StoredFiles_QrFileId1",
                table: "SchoolPaymentMethods",
                column: "QrFileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");
        }
    }
}
