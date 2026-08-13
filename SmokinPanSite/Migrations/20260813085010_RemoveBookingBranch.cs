using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmokinPanSite.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBookingBranch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Branch",
                table: "BookingRequests");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Branch",
                table: "BookingRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
