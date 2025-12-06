using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SolarEnergy.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUniqueConstraintQuotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove o índice único que limitava a 1 orçamento por cliente-empresa
            migrationBuilder.DropIndex(
                name: "IX_Quotes_ClientId_CompanyId",
                table: "Quotes");

            // Criar um índice normal (não único) para performance
            migrationBuilder.CreateIndex(
                name: "IX_Quotes_ClientId_CompanyId",
                table: "Quotes",
                columns: new[] { "ClientId", "CompanyId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverter: remover índice normal e recriar único
            migrationBuilder.DropIndex(
                name: "IX_Quotes_ClientId_CompanyId",
                table: "Quotes");

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_ClientId_CompanyId",
                table: "Quotes",
                columns: new[] { "ClientId", "CompanyId" },
                unique: true);
        }
    }
}
