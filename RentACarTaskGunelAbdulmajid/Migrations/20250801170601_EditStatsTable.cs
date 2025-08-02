using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACarTaskGunelAbdulmajid.Migrations
{
    /// <inheritdoc />
    public partial class EditStatsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Statistics",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "Statistics",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Statistics");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "Statistics");
        }
    }
}
