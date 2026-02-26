using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockManagement1MVC.Migrations
{
    /// <inheritdoc />
    public partial class AddQuantityToStockEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "StockEntries",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "StockEntries");
        }
    }
}
