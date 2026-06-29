using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb54745 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NoticesAttachment_Notices_NoticeId1",
                table: "NoticesAttachment");

            migrationBuilder.DropIndex(
                name: "IX_NoticesAttachment_NoticeId1",
                table: "NoticesAttachment");

            migrationBuilder.DropColumn(
                name: "NoticeId1",
                table: "NoticesAttachment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NoticeId1",
                table: "NoticesAttachment",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NoticesAttachment_NoticeId1",
                table: "NoticesAttachment",
                column: "NoticeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_NoticesAttachment_Notices_NoticeId1",
                table: "NoticesAttachment",
                column: "NoticeId1",
                principalTable: "Notices",
                principalColumn: "Id");
        }
    }
}
