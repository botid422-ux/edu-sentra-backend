using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class newforstudymaterial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentMaterialAttachments_StoredFiles_FileId1",
                table: "StudentMaterialAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentMaterialAttachments_StudentMaterials_StudyMaterialId1",
                table: "StudentMaterialAttachments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentMaterials_AspNetUsers_PublishedByUserId1",
                table: "StudentMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentMaterials_Schools_SchoolId1",
                table: "StudentMaterials");

            migrationBuilder.DropIndex(
                name: "IX_StudentMaterials_PublishedByUserId1",
                table: "StudentMaterials");

            migrationBuilder.DropIndex(
                name: "IX_StudentMaterials_SchoolId1",
                table: "StudentMaterials");

            migrationBuilder.DropIndex(
                name: "IX_StudentMaterialAttachments_FileId1",
                table: "StudentMaterialAttachments");

            migrationBuilder.DropIndex(
                name: "IX_StudentMaterialAttachments_StudyMaterialId1",
                table: "StudentMaterialAttachments");

            migrationBuilder.DropColumn(
                name: "PublishedByUserId1",
                table: "StudentMaterials");

            migrationBuilder.DropColumn(
                name: "SchoolId1",
                table: "StudentMaterials");

            migrationBuilder.DropColumn(
                name: "FileId1",
                table: "StudentMaterialAttachments");

            migrationBuilder.DropColumn(
                name: "StudyMaterialId1",
                table: "StudentMaterialAttachments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PublishedByUserId1",
                table: "StudentMaterials",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolId1",
                table: "StudentMaterials",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileId1",
                table: "StudentMaterialAttachments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudyMaterialId1",
                table: "StudentMaterialAttachments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterials_PublishedByUserId1",
                table: "StudentMaterials",
                column: "PublishedByUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterials_SchoolId1",
                table: "StudentMaterials",
                column: "SchoolId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterialAttachments_FileId1",
                table: "StudentMaterialAttachments",
                column: "FileId1");

            migrationBuilder.CreateIndex(
                name: "IX_StudentMaterialAttachments_StudyMaterialId1",
                table: "StudentMaterialAttachments",
                column: "StudyMaterialId1");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentMaterialAttachments_StoredFiles_FileId1",
                table: "StudentMaterialAttachments",
                column: "FileId1",
                principalTable: "StoredFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentMaterialAttachments_StudentMaterials_StudyMaterialId1",
                table: "StudentMaterialAttachments",
                column: "StudyMaterialId1",
                principalTable: "StudentMaterials",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentMaterials_AspNetUsers_PublishedByUserId1",
                table: "StudentMaterials",
                column: "PublishedByUserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentMaterials_Schools_SchoolId1",
                table: "StudentMaterials",
                column: "SchoolId1",
                principalTable: "Schools",
                principalColumn: "Id");
        }
    }
}
