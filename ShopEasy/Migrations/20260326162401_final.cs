using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopEasy.Migrations
{
    /// <inheritdoc />
    public partial class final : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerId1",
                schema: "shop",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductId1",
                schema: "shop",
                table: "Reviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderId1",
                schema: "shop",
                table: "Payments",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 1,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 2,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 3,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 4,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 5,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 6,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 7,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 8,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 9,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 10,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 11,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 12,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 13,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 14,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 15,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 16,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 17,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 18,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 19,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 20,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 21,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 22,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 23,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 24,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 25,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 26,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 27,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 28,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 29,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 30,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 31,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 32,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 33,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 34,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 35,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 36,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 37,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 38,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 39,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 40,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 41,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 42,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 43,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 44,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 45,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 46,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 47,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 48,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 49,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 50,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 51,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 52,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 53,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 54,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 55,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 56,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 57,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 58,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 59,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 60,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 61,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 62,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 63,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 64,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 65,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 66,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 67,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 68,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 69,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 70,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 71,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 72,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 73,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 74,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 75,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 76,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 77,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 78,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 79,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 80,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 81,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 82,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 83,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 84,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 85,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 86,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 87,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 88,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 89,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 90,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 91,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 92,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 93,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 94,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 95,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 96,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 97,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 98,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 99,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 100,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 101,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 102,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 103,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 104,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 105,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 106,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 107,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 108,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 109,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 110,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 111,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 112,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 113,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 114,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 115,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 116,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 117,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 118,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 119,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 120,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 121,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 122,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 123,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 124,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 125,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 126,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 127,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 128,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 129,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Payments",
                keyColumn: "PaymentId",
                keyValue: 130,
                column: "OrderId1",
                value: null);

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 1,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 2,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 3,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 4,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 5,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 6,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 7,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 8,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 9,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 10,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 11,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 12,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 13,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 14,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 15,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 16,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 17,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 18,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 19,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 20,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 21,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 22,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 23,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 24,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 25,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 26,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 27,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 28,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 29,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 30,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 31,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 32,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 33,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 34,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 35,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 36,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 37,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 38,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 39,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 40,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 41,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 42,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 43,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 44,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 45,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 46,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 47,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 48,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 49,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 50,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 51,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 52,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 53,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 54,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 55,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 56,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 57,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 58,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 59,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 60,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 61,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 62,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 63,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 64,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 65,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 66,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 67,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 68,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 69,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 70,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 71,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 72,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 73,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 74,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 75,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 76,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 77,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 78,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 79,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 80,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 81,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 82,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 83,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 84,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 85,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 86,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 87,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 88,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 89,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 90,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 91,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 92,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 93,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 94,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 95,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 96,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 97,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 98,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 99,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 100,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 101,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 102,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 103,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 104,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 105,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 106,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 107,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 108,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 109,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 110,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 111,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 112,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 113,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 114,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 115,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 116,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 117,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 118,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 119,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                schema: "shop",
                table: "Reviews",
                keyColumn: "ReviewId",
                keyValue: 120,
                columns: new[] { "CustomerId1", "ProductId1" },
                values: new object[] { null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_CustomerId1",
                schema: "shop",
                table: "Reviews",
                column: "CustomerId1");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ProductId1",
                schema: "shop",
                table: "Reviews",
                column: "ProductId1");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId1",
                schema: "shop",
                table: "Payments",
                column: "OrderId1",
                unique: true,
                filter: "[OrderId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Orders_OrderId1",
                schema: "shop",
                table: "Payments",
                column: "OrderId1",
                principalSchema: "shop",
                principalTable: "Orders",
                principalColumn: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Customers_CustomerId1",
                schema: "shop",
                table: "Reviews",
                column: "CustomerId1",
                principalSchema: "shop",
                principalTable: "Customers",
                principalColumn: "Customer_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Products_ProductId1",
                schema: "shop",
                table: "Reviews",
                column: "ProductId1",
                principalSchema: "shop",
                principalTable: "Products",
                principalColumn: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Orders_OrderId1",
                schema: "shop",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Customers_CustomerId1",
                schema: "shop",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Products_ProductId1",
                schema: "shop",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_CustomerId1",
                schema: "shop",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_ProductId1",
                schema: "shop",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Payments_OrderId1",
                schema: "shop",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CustomerId1",
                schema: "shop",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "ProductId1",
                schema: "shop",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "OrderId1",
                schema: "shop",
                table: "Payments");
        }
    }
}
