using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PayOsDemo.Migrations
{
    /// <inheritdoc />
    public partial class AddWwalletidintoTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WalletId",
                table: "Transactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WalletId",
                table: "Transactions");
        }
    }
}
