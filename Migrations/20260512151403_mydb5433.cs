using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb5433 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FeeReceiptReversals_AspNetUsers_ReversedByUserId1",
                table: "FeeReceiptReversals");

            migrationBuilder.DropForeignKey(
                name: "FK_FeeReceipts_AspNetUsers_GeneratedByUserId1",
                table: "FeeReceipts");

            migrationBuilder.DropForeignKey(
                name: "FK_FeeReceipts_Students_StudentId1",
                table: "FeeReceipts");

            migrationBuilder.DropIndex(
                name: "IX_FeeReceipts_GeneratedByUserId1",
                table: "FeeReceipts");

            migrationBuilder.DropIndex(
                name: "IX_FeeReceipts_StudentId1",
                table: "FeeReceipts");

            migrationBuilder.DropIndex(
                name: "IX_FeeReceiptReversals_ReversedByUserId1",
                table: "FeeReceiptReversals");

            migrationBuilder.DropColumn(
                name: "GeneratedByUserId1",
                table: "FeeReceipts");

            migrationBuilder.DropColumn(
                name: "StudentId1",
                table: "FeeReceipts");

            migrationBuilder.DropColumn(
                name: "ReversedByUserId1",
                table: "FeeReceiptReversals");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GeneratedByUserId1",
                table: "FeeReceipts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudentId1",
                table: "FeeReceipts",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReversedByUserId1",
                table: "FeeReceiptReversals",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_GeneratedByUserId1",
                table: "FeeReceipts",
                column: "GeneratedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceipts_StudentId1",
                table: "FeeReceipts",
                column: "StudentId1");

            migrationBuilder.CreateIndex(
                name: "IX_FeeReceiptReversals_ReversedByUserId1",
                table: "FeeReceiptReversals",
                column: "ReversedByUserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceiptReversals_AspNetUsers_ReversedByUserId1",
                table: "FeeReceiptReversals",
                column: "ReversedByUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceipts_AspNetUsers_GeneratedByUserId1",
                table: "FeeReceipts",
                column: "GeneratedByUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeeReceipts_Students_StudentId1",
                table: "FeeReceipts",
                column: "StudentId1",
                principalTable: "Students",
                principalColumn: "Id");
        }
    }
}
