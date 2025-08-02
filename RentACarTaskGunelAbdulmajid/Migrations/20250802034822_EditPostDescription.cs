using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACarTaskGunelAbdulmajid.Migrations
{
    /// <inheritdoc />
    public partial class EditPostDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Entrance",
                table: "Posts",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Posts",
                newName: "Entrance");
        }
    }
}
