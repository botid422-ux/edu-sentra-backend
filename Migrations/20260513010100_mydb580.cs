using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class mydb580 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_AspNetUsers_CreatedByUserId1",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_AspNetUsers_PublishedByUserId1",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_CreatedByUserId1",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_PublishedByUserId1",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId1",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "PublishedByUserId1",
                table: "Events");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId1",
                table: "Events",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublishedByUserId1",
                table: "Events",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Events_CreatedByUserId1",
                table: "Events",
                column: "CreatedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Events_PublishedByUserId1",
                table: "Events",
                column: "PublishedByUserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_AspNetUsers_CreatedByUserId1",
                table: "Events",
                column: "CreatedByUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_AspNetUsers_PublishedByUserId1",
                table: "Events",
                column: "PublishedByUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
