using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelBooking.API.Migrations
{
    /// <inheritdoc />
    public partial class BookingRoomTypeAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "RoomId",
                table: "Bookings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "RoomTypeId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Populate RoomTypeId from existing Room -> RoomType relationship
            migrationBuilder.Sql(@"
                UPDATE b
                SET b.RoomTypeId = r.RoomTypeId
                FROM Bookings b
                INNER JOIN Rooms r ON b.RoomId = r.Id
                WHERE b.RoomId IS NOT NULL
            ");

            // Fix any bookings still with RoomTypeId = 0 (e.g. RoomId was NULL)
            // Assign them to the first available RoomType to satisfy the FK constraint
            migrationBuilder.Sql(@"
                UPDATE Bookings
                SET RoomTypeId = (SELECT TOP 1 Id FROM RoomTypes ORDER BY Id)
                WHERE RoomTypeId = 0
                  AND EXISTS (SELECT 1 FROM RoomTypes)
            ");

            // Delete any remaining orphaned bookings if no RoomTypes exist at all
            migrationBuilder.Sql(@"
                DELETE FROM Bookings
                WHERE RoomTypeId = 0
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomTypeId",
                table: "Bookings",
                column: "RoomTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_RoomTypes_RoomTypeId",
                table: "Bookings",
                column: "RoomTypeId",
                principalTable: "RoomTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_RoomTypes_RoomTypeId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_RoomTypeId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "RoomTypeId",
                table: "Bookings");

            migrationBuilder.AlterColumn<int>(
                name: "RoomId",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
