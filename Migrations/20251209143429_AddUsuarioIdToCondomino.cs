using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrabalhoElvis2.Migrations
{
    /// <inheritdoc />
    public partial class AddUsuarioIdToCondomino : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UsuarioId",
                table: "Condominos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Condominos_UsuarioId",
                table: "Condominos",
                column: "UsuarioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Condominos_Usuarios_UsuarioId",
                table: "Condominos",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Condominos_Usuarios_UsuarioId",
                table: "Condominos");

            migrationBuilder.DropIndex(
                name: "IX_Condominos_UsuarioId",
                table: "Condominos");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Condominos");
        }
    }
}
