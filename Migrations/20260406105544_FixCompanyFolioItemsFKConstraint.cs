using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class FixCompanyFolioItemsFKConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the FK if it somehow partially exists (idempotent safety)
            migrationBuilder.Sql(@"
                IF EXISTS (
                    SELECT 1 FROM sys.foreign_keys
                    WHERE name = 'FK_CompanyFolioItems_CompanyFolioTransactions_CompanyFolioTransactionId'
                )
                BEGIN
                    ALTER TABLE CompanyFolioItems
                    DROP CONSTRAINT FK_CompanyFolioItems_CompanyFolioTransactions_CompanyFolioTransactionId
                END
            ");

            // Delete orphaned rows that would violate the FK (value 0 or no matching transaction)
            migrationBuilder.Sql(@"
                DELETE FROM CompanyFolioItems
                WHERE CompanyFolioTransactionId = 0
                   OR CompanyFolioTransactionId NOT IN (SELECT Id FROM CompanyFolioTransactions)
            ");

            // Now safely add the FK constraint
            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolioTransactions_CompanyFolioTransactionId",
                table: "CompanyFolioItems",
                column: "CompanyFolioTransactionId",
                principalTable: "CompanyFolioTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolioTransactions_CompanyFolioTransactionId",
                table: "CompanyFolioItems");
        }
    }
}
