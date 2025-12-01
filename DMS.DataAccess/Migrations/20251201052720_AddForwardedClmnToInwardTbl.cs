using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DMS.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddForwardedClmnToInwardTbl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Forwarded",
                table: "InwardMaster",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Forwarded",
                table: "InwardMaster");
        }
    }
}
