using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication3.Migrations
{
    /// <inheritdoc />
    public partial class mig4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductItem_OrderDetails_OrderId",
                table: "ProductItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductItem",
                table: "ProductItem");

            migrationBuilder.RenameTable(
                name: "ProductItem",
                newName: "ProductItems");

            migrationBuilder.RenameIndex(
                name: "IX_ProductItem_OrderId",
                table: "ProductItems",
                newName: "IX_ProductItems_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductItems",
                table: "ProductItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductItems_OrderDetails_OrderId",
                table: "ProductItems",
                column: "OrderId",
                principalTable: "OrderDetails",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductItems_OrderDetails_OrderId",
                table: "ProductItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductItems",
                table: "ProductItems");

            migrationBuilder.RenameTable(
                name: "ProductItems",
                newName: "ProductItem");

            migrationBuilder.RenameIndex(
                name: "IX_ProductItems_OrderId",
                table: "ProductItem",
                newName: "IX_ProductItem_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductItem",
                table: "ProductItem",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductItem_OrderDetails_OrderId",
                table: "ProductItem",
                column: "OrderId",
                principalTable: "OrderDetails",
                principalColumn: "OrderId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
