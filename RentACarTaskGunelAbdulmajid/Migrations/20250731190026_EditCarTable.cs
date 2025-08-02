using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACarTaskGunelAbdulmajid.Migrations
{
    /// <inheritdoc />
    public partial class EditCarTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Luggage",
                table: "Cars",
                newName: "CountOfSeats");

            migrationBuilder.RenameColumn(
                name: "DoorCount",
                table: "Cars",
                newName: "CountOfDoors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CountOfSeats",
                table: "Cars",
                newName: "Luggage");

            migrationBuilder.RenameColumn(
                name: "CountOfDoors",
                table: "Cars",
                newName: "DoorCount");
        }
    }
}
