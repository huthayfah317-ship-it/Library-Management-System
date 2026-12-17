using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class ChangeStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           /* migrationBuilder.DropForeignKey(
                name: "FK_tblBook_tblAuthor_AutherId",
                table: "tblBook");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblBook",
                table: "tblBook");

            migrationBuilder.DropIndex(
                name: "IX_tblBook_AutherId",
                table: "tblBook");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblAuthor",
                table: "tblAuthor");

            migrationBuilder.DropColumn(
                name: "AutherId",
                table: "tblBook");

            migrationBuilder.DropColumn(
                name: "Des",
                table: "tblBook");

            migrationBuilder.RenameTable(
                name: "tblBook",
                newName: "Books");

            migrationBuilder.RenameTable(
                name: "tblAuthor",
                newName: "Authors");*/

        /*    migrationBuilder.RenameColumn(
                name: "Title",
                table: "Books",
                newName: "Type");
                
                migrationBuilder.DropColumn(
                name: "Type",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "ISBN",
                table: "Books",
                newName: "Title");
                
                migrationBuilder.AddColumn<int>(
                name: "ISBN",
                table: "Books",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
                
              /*migrationBuilder.AddColumn<int>(
                name: "AuthorId",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0);*/

          /*  migrationBuilder.AddColumn<int>(
                name: "AuthorId",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0);*/

         /*   migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Books",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "PublicationYear",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Biography",
                table: "Authors",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Books",
                table: "Books",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Authors",
                table: "Authors",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");*/

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Authors_AuthorId",
                table: "Books",
                column: "AuthorId",
                principalTable: "Authors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Authors_AuthorId",
                table: "Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Books",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_AuthorId",
                table: "Books");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Authors",
                table: "Authors");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "PublicationYear",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "Biography",
                table: "Authors");

            migrationBuilder.RenameTable(
                name: "Books",
                newName: "tblBook");

            migrationBuilder.RenameTable(
                name: "Authors",
                newName: "tblAuthor");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "tblBook",
                newName: "Type");

            migrationBuilder.RenameColumn(
                name: "ISBN",
                table: "tblBook",
                newName: "Name");

            migrationBuilder.AddColumn<int>(
                name: "AutherId",
                table: "tblBook",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Des",
                table: "tblBook",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblBook",
                table: "tblBook",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblAuthor",
                table: "tblAuthor",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_tblBook_AutherId",
                table: "tblBook",
                column: "AutherId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblBook_tblAuthor_AutherId",
                table: "tblBook",
                column: "AutherId",
                principalTable: "tblAuthor",
                principalColumn: "Id");
        }
    }
}
