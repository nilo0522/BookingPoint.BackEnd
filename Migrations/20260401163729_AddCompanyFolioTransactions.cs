using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyFolioTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolios_CompanyFolioId",
                table: "CompanyFolioItems");

            migrationBuilder.AddColumn<int>(
                name: "CompanyFolioTransactionId",
                table: "CompanyFolioItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CompanyFolioTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyFolioId = table.Column<int>(type: "int", nullable: false),
                    TransactionNumber = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CheckOutDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RoomName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BillingArrangement = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LessDeposit = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    IncidentalFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ServiceCharge = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    VatAmount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    AmountPayable = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyFolioTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CompanyFolioTransactions_CompanyFolios_CompanyFolioId",
                        column: x => x.CompanyFolioId,
                        principalTable: "CompanyFolios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyFolioItems_CompanyFolioTransactionId",
                table: "CompanyFolioItems",
                column: "CompanyFolioTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyFolioTransactions_CompanyFolioId",
                table: "CompanyFolioTransactions",
                column: "CompanyFolioId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyFolioTransactions_CompanyFolioId_TransactionNumber",
                table: "CompanyFolioTransactions",
                columns: new[] { "CompanyFolioId", "TransactionNumber" },
                unique: true);

            // Remove any existing CompanyFolioItems that would violate the new FK
            // (they have CompanyFolioTransactionId = 0 which doesn't exist)
            migrationBuilder.Sql(@"
                DELETE FROM CompanyFolioItems
                WHERE CompanyFolioTransactionId = 0
                  OR CompanyFolioTransactionId NOT IN (SELECT Id FROM CompanyFolioTransactions)
            ");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolioTransactions_CompanyFolioTransactionId",
                table: "CompanyFolioItems",
                column: "CompanyFolioTransactionId",
                principalTable: "CompanyFolioTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolios_CompanyFolioId",
                table: "CompanyFolioItems",
                column: "CompanyFolioId",
                principalTable: "CompanyFolios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolioTransactions_CompanyFolioTransactionId",
                table: "CompanyFolioItems");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolios_CompanyFolioId",
                table: "CompanyFolioItems");

            migrationBuilder.DropTable(
                name: "CompanyFolioTransactions");

            migrationBuilder.DropIndex(
                name: "IX_CompanyFolioItems_CompanyFolioTransactionId",
                table: "CompanyFolioItems");

            migrationBuilder.DropColumn(
                name: "CompanyFolioTransactionId",
                table: "CompanyFolioItems");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFolioItems_CompanyFolios_CompanyFolioId",
                table: "CompanyFolioItems",
                column: "CompanyFolioId",
                principalTable: "CompanyFolios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
