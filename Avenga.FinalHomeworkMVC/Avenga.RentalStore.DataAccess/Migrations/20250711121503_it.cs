using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Avenga.RentalStore.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class it : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 1, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2823), new DateTime(2025, 7, 6, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2827) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 3, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2829), new DateTime(2025, 7, 9, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2831) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 4, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2833), new DateTime(2025, 7, 10, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2834) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 6, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2836), new DateTime(2025, 7, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2837) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 29, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2839), new DateTime(2025, 7, 4, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2840) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 8, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2842), new DateTime(2025, 7, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2843) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 7, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2845), new DateTime(2025, 7, 10, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2846) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 9, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2848), new DateTime(2025, 7, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2849) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 5, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2851), new DateTime(2025, 7, 9, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2852) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 10, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2854), new DateTime(2025, 7, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2855) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 1, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2619));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2024, 11, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2677));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2024, 7, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2684));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 4, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2687));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2023, 7, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2689));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2024, 9, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2691));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 2, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2693));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 6, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2696));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2024, 12, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2698));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 3, 11, 14, 15, 3, 568, DateTimeKind.Local).AddTicks(2700));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 1, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9217), new DateTime(2025, 7, 6, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9222) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 3, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9224), new DateTime(2025, 7, 9, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9225) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 4, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9227), new DateTime(2025, 7, 10, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9228) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 6, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9230), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9231) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 6, 29, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9232), new DateTime(2025, 7, 4, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9234) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 8, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9235), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9236) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 7, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9238), new DateTime(2025, 7, 10, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9239) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 9, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9241), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9242) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 5, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9244), new DateTime(2025, 7, 9, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9245) });

            migrationBuilder.UpdateData(
                table: "Rentals",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "RentedOn", "ReturnedOn" },
                values: new object[] { new DateTime(2025, 7, 10, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9247), new DateTime(2025, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9248) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 1, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(8951));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2024, 11, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9003));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2024, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9007));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 4, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9012));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2023, 7, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9014));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2024, 9, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9017));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 2, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9019));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 6, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9021));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2024, 12, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9023));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 3, 11, 13, 54, 46, 14, DateTimeKind.Local).AddTicks(9025));
        }
    }
}
