using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project.Migrations
{
    /// <inheritdoc />
    public partial class updatingCompositeKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_product_Attributes_Attributes",
                table: "product_Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_product_Attributes_Product",
                table: "product_Attributes");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Attributes_Attributes",
                table: "product_Attributes",
                column: "AttributeID",
                principalTable: "Attributes",
                principalColumn: "AttributeID");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Attributes_Products",
                table: "product_Attributes",
                column: "ProductID",
                principalTable: "Product",
                principalColumn: "ProductID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Attributes_Attributes",
                table: "product_Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Attributes_Products",
                table: "product_Attributes");

            migrationBuilder.AddForeignKey(
                name: "FK_product_Attributes_Attributes",
                table: "product_Attributes",
                column: "AttributeID",
                principalTable: "Attributes",
                principalColumn: "AttributeID");

            migrationBuilder.AddForeignKey(
                name: "FK_product_Attributes_Product",
                table: "product_Attributes",
                column: "ProductID",
                principalTable: "Product",
                principalColumn: "ProductID");
        }
    }
}
