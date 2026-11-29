using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TireManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentReversalLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReversalReason",
                table: "JournalEntries",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReversesTransactionId",
                table: "JournalEntries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_ReversesTransactionId",
                table: "JournalEntries",
                column: "ReversesTransactionId",
                unique: true,
                filter: "[ReversesTransactionId] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_JournalEntries_Reversal",
                table: "JournalEntries",
                sql: "([ReversesTransactionId] IS NULL AND [ReversalReason] IS NULL) OR ([ReversesTransactionId] IS NOT NULL AND [ReversesTransactionId] <> [Id] AND [ReversalReason] IS NOT NULL AND LEN(LTRIM(RTRIM([ReversalReason]))) > 0)");

            migrationBuilder.AddForeignKey(
                name: "FK_JournalEntries_JournalEntries_ReversesTransactionId",
                table: "JournalEntries",
                column: "ReversesTransactionId",
                principalTable: "JournalEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JournalEntries_JournalEntries_ReversesTransactionId",
                table: "JournalEntries");

            migrationBuilder.DropIndex(
                name: "IX_JournalEntries_ReversesTransactionId",
                table: "JournalEntries");

            migrationBuilder.DropCheckConstraint(
                name: "CK_JournalEntries_Reversal",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "ReversalReason",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "ReversesTransactionId",
                table: "JournalEntries");
        }
    }
}
