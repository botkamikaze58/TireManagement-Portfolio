using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TireManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class LinkMoneyToCustomerSupplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CustomerId",
                table: "JournalEntries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseInvoiceId",
                table: "JournalEntries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SalesInvoiceId",
                table: "JournalEntries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierId",
                table: "JournalEntries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_CustomerId",
                table: "JournalEntries",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_PurchaseInvoiceId",
                table: "JournalEntries",
                column: "PurchaseInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_SalesInvoiceId",
                table: "JournalEntries",
                column: "SalesInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_SupplierId",
                table: "JournalEntries",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntries_Customers_CustomerId",
                table: "JournalEntries",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntries_PurchaseInvoices_PurchaseInvoiceId",
                table: "JournalEntries",
                column: "PurchaseInvoiceId",
                principalTable: "PurchaseInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntries_SalesInvoices_SalesInvoiceId",
                table: "JournalEntries",
                column: "SalesInvoiceId",
                principalTable: "SalesInvoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntries_Suppliers_SupplierId",
                table: "JournalEntries",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntries_Customers_CustomerId",
                table: "JournalEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntries_PurchaseInvoices_PurchaseInvoiceId",
                table: "JournalEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntries_SalesInvoices_SalesInvoiceId",
                table: "JournalEntries");

            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntries_Suppliers_SupplierId",
                table: "JournalEntries");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntries_CustomerId",
                table: "JournalEntries");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntries_PurchaseInvoiceId",
                table: "JournalEntries");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntries_SalesInvoiceId",
                table: "JournalEntries");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntries_SupplierId",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "PurchaseInvoiceId",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "SalesInvoiceId",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "JournalEntries");
        }
    }
}
