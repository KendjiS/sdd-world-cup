using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortalCopa26.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarChaveamentoMataMata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "JogoOrigemMandanteId",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JogoOrigemVisitanteId",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PenaltisMandante",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PenaltisVisitante",
                table: "Jogos",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoVagaMandante",
                table: "Jogos",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoVagaVisitante",
                table: "Jogos",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_JogoOrigemMandanteId",
                table: "Jogos",
                column: "JogoOrigemMandanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Jogos_JogoOrigemVisitanteId",
                table: "Jogos",
                column: "JogoOrigemVisitanteId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Jogos_OrigemMandante",
                table: "Jogos",
                sql: "(JogoOrigemMandanteId IS NULL AND TipoVagaMandante IS NULL) OR (JogoOrigemMandanteId IS NOT NULL AND TipoVagaMandante IS NOT NULL AND SelecaoMandanteId IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Jogos_OrigemVisitante",
                table: "Jogos",
                sql: "(JogoOrigemVisitanteId IS NULL AND TipoVagaVisitante IS NULL) OR (JogoOrigemVisitanteId IS NOT NULL AND TipoVagaVisitante IS NOT NULL AND SelecaoVisitanteId IS NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemMandanteId",
                table: "Jogos",
                column: "JogoOrigemMandanteId",
                principalTable: "Jogos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemVisitanteId",
                table: "Jogos",
                column: "JogoOrigemVisitanteId",
                principalTable: "Jogos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemMandanteId",
                table: "Jogos");

            migrationBuilder.DropForeignKey(
                name: "FK_Jogos_Jogos_JogoOrigemVisitanteId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_JogoOrigemMandanteId",
                table: "Jogos");

            migrationBuilder.DropIndex(
                name: "IX_Jogos_JogoOrigemVisitanteId",
                table: "Jogos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Jogos_OrigemMandante",
                table: "Jogos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Jogos_OrigemVisitante",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "JogoOrigemMandanteId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "JogoOrigemVisitanteId",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "PenaltisMandante",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "PenaltisVisitante",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "TipoVagaMandante",
                table: "Jogos");

            migrationBuilder.DropColumn(
                name: "TipoVagaVisitante",
                table: "Jogos");
        }
    }
}
