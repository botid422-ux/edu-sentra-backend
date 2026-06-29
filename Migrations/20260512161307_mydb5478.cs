using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb5478 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notices_AspNetUsers_PublishedByUserId1",
                table: "Notices");

            migrationBuilder.DropForeignKey(
                name: "FK_NoticesAttachment_StoredFiles_FileId1",
                table: "NoticesAttachment");

            migrationBuilder.DropIndex(
                name: "IX_NoticesAttachment_FileId1",
                table: "NoticesAttachment");

            migrationBuilder.DropIndex(
                name: "IX_Notices_PublishedByUserId1",
                table: "Notices");

            migrationBuilder.DropColumn(
                name: "FileId1",
                table: "NoticesAttachment");

            migrationBuilder.DropColumn(
                name: "PublishedByUserId1",
                table: "Notices");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FileId1",
                table: "NoticesAttachment",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublishedByUserId1",
                table: "Notices",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NoticesAttachment_FileId1",
                table: "NoticesAttachment",
                column: "FileId1");

            migrationBuilder.CreateIndex(
                name: "IX_Notices_PublishedByUserId1",
                table: "Notices",
                column: "PublishedByUserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Notices_AspNetUsers_PublishedByUserId1",
                table: "Notices",
                column: "PublishedByUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NoticesAttachment_StoredFiles_FileId1",
                table: "NoticesAttachment",
                column: "FileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");
        }
    }
}
