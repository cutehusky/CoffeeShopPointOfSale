using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class NullableVoucher : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Vouchers_AppliedVoucherId",
                table: "Orders");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Vouchers_AppliedVoucherId",
                table: "Orders",
                column: "AppliedVoucherId",
                principalTable: "Vouchers",
                principalColumn: "VoucherId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Vouchers_AppliedVoucherId",
                table: "Orders");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Vouchers_AppliedVoucherId",
                table: "Orders",
                column: "AppliedVoucherId",
                principalTable: "Vouchers",
                principalColumn: "VoucherId");
        }
    }
}
