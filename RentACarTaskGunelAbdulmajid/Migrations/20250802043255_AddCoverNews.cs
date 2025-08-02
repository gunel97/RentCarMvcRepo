using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACarTaskGunelAbdulmajid.Migrations
{
    /// <inheritdoc />
    public partial class AddCoverNews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                table: "Posts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverImageUrl",
                table: "Posts");
        }
    }
}
