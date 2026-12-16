using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PanzioProject.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomTypePriceConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_RoomType_Name",
                table: "RoomType");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RoomType_Capacity",
                table: "RoomType",
                sql: "\"Capacity\" BETWEEN 1 AND 10");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RoomType_PricePerNight",
                table: "RoomType",
                sql: "\"PricePerNight\" > 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_RoomType_Capacity",
                table: "RoomType");

            migrationBuilder.DropCheckConstraint(
                name: "CK_RoomType_PricePerNight",
                table: "RoomType");

            migrationBuilder.AddCheckConstraint(
                name: "CK_RoomType_Name",
                table: "RoomType",
                sql: "\"Capacity\" BETWEEN 1 AND 10");
        }
    }
}
