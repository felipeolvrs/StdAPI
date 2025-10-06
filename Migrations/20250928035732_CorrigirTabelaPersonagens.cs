using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto.Migrations
{
    /// <inheritdoc />
    public partial class CorrigirTabelaPersonagens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_MyDatabase",
                table: "MyDatabase");

            migrationBuilder.RenameTable(
                name: "MyDatabase",
                newName: "Personagens");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Personagens",
                table: "Personagens",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Personagens",
                table: "Personagens");

            migrationBuilder.RenameTable(
                name: "Personagens",
                newName: "MyDatabase");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MyDatabase",
                table: "MyDatabase",
                column: "Id");
        }
    }
}
