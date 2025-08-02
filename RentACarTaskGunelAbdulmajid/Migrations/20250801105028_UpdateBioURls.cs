using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACarTaskGunelAbdulmajid.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBioURls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AddressIconUrl",
                table: "Bios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmailIconUrl",
                table: "Bios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PdfIconUrl",
                table: "Bios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneIconUrl",
                table: "Bios",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressIconUrl",
                table: "Bios");

            migrationBuilder.DropColumn(
                name: "EmailIconUrl",
                table: "Bios");

            migrationBuilder.DropColumn(
                name: "PdfIconUrl",
                table: "Bios");

            migrationBuilder.DropColumn(
                name: "PhoneIconUrl",
                table: "Bios");
        }
    }
}
