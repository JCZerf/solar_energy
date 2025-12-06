using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SolarEnergy.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyParametersBusinessFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Criar a tabela CompanyParameters primeiro
            migrationBuilder.CreateTable(
                name: "CompanyParameters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ConsumptionPerKwp = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    InstallDiscountPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    MaintenancePercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    MinSystemSizeKwp = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    RentalAnnualIncreasePercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    RentalDiscountPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    RentalFactorPercent = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 0m),
                    RentalMinMonthly = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    RentalSetupPerKwp = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    SystemPricePerKwp = table.Column<decimal>(type: "decimal(18,2)", nullable: false, defaultValue: 0m),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyParameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyParameters_AspNetUsers_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyParameters_CompanyId",
                table: "CompanyParameters",
                column: "CompanyId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyParameters");
        }
    }
}
