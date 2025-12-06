using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SolarEnergy.Migrations
{
    /// <inheritdoc />
    public partial class RestoreUniqueConstraintQuotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Primeiro, remover quotes duplicados mantendo apenas o mais recente por cliente-empresa
            migrationBuilder.Sql(@"
                WITH DuplicateQuotes AS (
                    SELECT 
                        QuoteId,
                        ROW_NUMBER() OVER (
                            PARTITION BY ClientId, CompanyId 
                            ORDER BY RequestDate DESC, QuoteId DESC
                        ) as RowNum
                    FROM Quotes
                )
                DELETE FROM Quotes 
                WHERE QuoteId IN (
                    SELECT QuoteId 
                    FROM DuplicateQuotes 
                    WHERE RowNum > 1
                );
            ");

            // Verificar se o índice existe e se é único
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT * FROM sys.indexes 
                    WHERE name = 'IX_Quotes_ClientId_CompanyId' 
                    AND object_id = OBJECT_ID('Quotes')
                    AND is_unique = 0
                )
                BEGIN
                    DROP INDEX IX_Quotes_ClientId_CompanyId ON Quotes;
                    CREATE UNIQUE INDEX IX_Quotes_ClientId_CompanyId ON Quotes (ClientId, CompanyId);
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remover a constraint única
            migrationBuilder.DropIndex(
                name: "IX_Quotes_ClientId_CompanyId",
                table: "Quotes");

            // Recriar apenas como índice não-único para performance
            migrationBuilder.CreateIndex(
                name: "IX_Quotes_ClientId_CompanyId",
                table: "Quotes",
                columns: new[] { "ClientId", "CompanyId" });
        }
    }
}
