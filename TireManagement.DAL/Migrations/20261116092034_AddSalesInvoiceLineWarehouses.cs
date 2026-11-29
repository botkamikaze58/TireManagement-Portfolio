using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TireManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesInvoiceLineWarehouses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WarehouseId",
                table: "SalesInvoiceDetails",
                type: "uniqueidentifier",
                nullable: true);

            // Delay compilation until the new column exists in idempotent scripts.
            migrationBuilder.Sql("""
                EXEC(N'UPDATE line
                    SET line.WarehouseId = invoice.WarehouseId
                    FROM SalesInvoiceDetails AS line
                    INNER JOIN SalesInvoices AS invoice ON invoice.Id = line.SalesInvoiceId
                    WHERE line.WarehouseId IS NULL');
                """);

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceDetails_WarehouseId",
                table: "SalesInvoiceDetails",
                column: "WarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceDetails_Warehouses_WarehouseId",
                table: "SalesInvoiceDetails",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceDetails_Warehouses_WarehouseId",
                table: "SalesInvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceDetails_WarehouseId",
                table: "SalesInvoiceDetails");

            migrationBuilder.DropColumn(
                name: "WarehouseId",
                table: "SalesInvoiceDetails");
        }
    }
}
