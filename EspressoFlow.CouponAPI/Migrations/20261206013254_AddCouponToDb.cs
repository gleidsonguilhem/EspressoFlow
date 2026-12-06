using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EspressoFlow.CouponAPI.Migrations;

/// <inheritdoc />
public partial class _20261206013254_AddCouponToDb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Coupons",
            columns: table => new
            {
                CouponId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CouponCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DiscountAmount = table.Column<double>(type: "float", nullable: false),
                MinAmount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Coupons", x => x.CouponId);
            });

        migrationBuilder.InsertData(
            table: "Coupons",
            columns: new[] { "CouponId", "CouponCode", "DiscountAmount", "MinAmount" },
            values: new object[,]
            {
                { 1, "Get 10% off on Latte", 0.0, 10 },
                { 2, "Get 15% off on Cappuccino", 0.0, 15 },
                { 3, "Get 20% off on Espresso", 0.0, 20 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Coupons");
    }
}
