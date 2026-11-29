using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TireManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class MoveSalesTaxToInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TaxPercent",
                table: "SalesInvoices",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: false,
                defaultValue: 0m);

            // Preserve existing invoice amounts and carry their old rate to the header.
            migrationBuilder.Sql("""
                UPDATE invoice
                SET TaxPercent = CASE
                    WHEN rates.LowRate = rates.HighRate THEN rates.LowRate
                    WHEN invoice.SubTotal > 0 THEN ROUND(invoice.TaxAmount * 100.0 / invoice.SubTotal, 6)
                    ELSE 0 END
                FROM SalesInvoices invoice
                OUTER APPLY (
                    SELECT MIN(TaxPercent) LowRate, MAX(TaxPercent) HighRate
                    FROM SalesInvoiceDetails line
                    WHERE line.SalesInvoiceId = invoice.Id
                ) rates;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaxPercent",
                table: "SalesInvoices");
        }
    }
}
